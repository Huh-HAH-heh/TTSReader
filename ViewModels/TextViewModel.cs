using BookReader.Logging;
using BookReader.Models;
using BookReader.Repositories;
using BookReader.Services;
using BookReader.TTS;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookReader.ViewModels;

public sealed class TextViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly Fb2BookTextParser _textParser;
    private readonly AndroidTtsService _tts;
    private readonly BookRepository _repository;
    private readonly Logger _logger;

    private readonly List<string> _currentParagraphs = new();
    private Task _pendingSave = Task.CompletedTask;

    private Book _book = null!;
    private BookDocument? _document;
    private int _currentChapter;
    private int _currentParagraphIndex;

    public event PropertyChangedEventHandler? PropertyChanged;

    public BookDocument? Document
    {
        get => _document;
        private set => SetField(ref _document, value);
    }

    public Book Book
    {
        get => _book;
        set
        {
            if (value == null || ReferenceEquals(_book, value))
                return;

            _book = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(BookTitle));
            LoadBook();
        }
    }

    public string BookTitle => _book?.Title ?? string.Empty;

    public string CurrentChapterTitle
    {
        get
        {
            if (Document == null ||
                _currentChapter < 0 ||
                _currentChapter >= Document.Chapters.Count)
            {
                return "Книга";
            }

            var title = Document.Chapters[_currentChapter].Title;

            return string.IsNullOrWhiteSpace(title)
                ? $"Глава {_currentChapter + 1}"
                : title;
        }
    }

    public string ChapterCounter =>
        Document == null || Document.Chapters.Count == 0
            ? "Нет глав"
            : $"Глава {_currentChapter + 1} из {Document.Chapters.Count}";

    public string CurrentParagraphText =>
        _currentParagraphs.Count == 0
            ? "В этой главе нет текста для отображения."
            : _currentParagraphs[_currentParagraphIndex];

    public string ProgressText =>
        _currentParagraphs.Count == 0
            ? "Нет абзацев"
            : $"Абзац {_currentParagraphIndex + 1} из {_currentParagraphs.Count}";

    public double PlaybackProgress =>
        _currentParagraphs.Count <= 1
            ? 0
            : (double)_currentParagraphIndex / (_currentParagraphs.Count - 1);

    public double TtsSpeechRate
    {
        get => _tts.SpeechRate;
        set
        {
            _tts.SetSpeechRate((float)value);
            OnPropertyChanged(nameof(TtsSpeechRateText));
        }
    }

    public string TtsSpeechRateText => $"{_tts.SpeechRate:0.0}×";

    public string PlayPauseText => _tts.IsSpeaking ? "Ⅱ" : "▶";

    public string PlaybackStatusText =>
        _tts.IsSpeaking
            ? "ОЗВУЧИВАНИЕ"
            : _tts.IsPaused
                ? "ПАУЗА"
                : "ГОТОВО К ЧТЕНИЮ";

    public ICommand TogglePlaybackCommand { get; }
    public ICommand StopPlaybackCommand { get; }
    public ICommand PreviousParagraphCommand { get; }
    public ICommand NextParagraphCommand { get; }

    public TextViewModel(
        Fb2BookTextParser textParser,
        AndroidTtsService tts,
        BookRepository repository,
        Logger logger)
    {
        _textParser = textParser;
        _tts = tts;
        _repository = repository;
        _logger = logger;

        TogglePlaybackCommand = new Command(TogglePlayback);
        StopPlaybackCommand = new Command(StopPlayback);
        PreviousParagraphCommand = new Command(async () => await MoveParagraphAsync(-1));
        NextParagraphCommand = new Command(async () => await MoveParagraphAsync(1));

        _tts.ParagraphStarted += OnParagraphStarted;
        _tts.ParagraphCompleted += OnParagraphCompleted;
        _tts.PlaybackStateChanged += OnPlaybackStateChanged;
    }

    private void LoadBook()
    {
        _tts.Stop();

        Document = _textParser.Parse(_book.FilePath);

        if (Document.Chapters.Count == 0)
        {
            _currentChapter = 0;
            _currentParagraphIndex = 0;
            _currentParagraphs.Clear();
            NotifyReaderChanged();
            QueueProgressSave();
            return;
        }

        _currentChapter = Math.Clamp(
            _book.LastChapterIndex,
            0,
            Document.Chapters.Count - 1);

        BuildCurrentParagraphs();

        if (_currentParagraphs.Count == 0)
        {
            MoveToReadableChapter(1);

            if (_currentParagraphs.Count == 0)
                MoveToReadableChapter(-1);
        }

        _currentParagraphIndex = _currentParagraphs.Count == 0
            ? 0
            : Math.Clamp(
                _book.LastParagraphIndex,
                0,
                _currentParagraphs.Count - 1);

        _book.LastOpenedAt = DateTime.UtcNow;
        QueueProgressSave();
        NotifyReaderChanged();
    }

    private void BuildCurrentParagraphs()
    {
        _currentParagraphs.Clear();

        if (Document == null ||
            _currentChapter < 0 ||
            _currentChapter >= Document.Chapters.Count)
        {
            return;
        }

        foreach (var paragraph in Document.Chapters[_currentChapter].Paragraphs)
        {
            var text = string.Concat(
                paragraph.Sentences.Select(sentence => sentence.Text)).Trim();

            if (!string.IsNullOrWhiteSpace(text))
                _currentParagraphs.Add(text);
        }
    }

    private void TogglePlayback()
    {
        if (_tts.IsSpeaking)
        {
            _tts.Pause();
        }
        else if (_tts.IsPaused)
        {
            _tts.Resume();
        }
        else if (_currentParagraphs.Count > 0)
        {
            _tts.Start(_currentParagraphs, _currentParagraphIndex);
        }

        NotifyPlaybackChanged();
    }

    private void StopPlayback()
    {
        _tts.Stop();
        QueueProgressSave();
        NotifyPlaybackChanged();
    }

    private async Task MoveParagraphAsync(int direction)
    {
        if (direction == 0 || Document == null || Document.Chapters.Count == 0)
            return;

        var wasPlaying = _tts.IsSpeaking;

        if (!TryMovePosition(direction))
        {
            NotifyReaderChanged();
            return;
        }

        _tts.Stop();
        QueueProgressSave();
        NotifyReaderChanged();

        // Skipping a paragraph while reading keeps playback going from the new position.
        if (wasPlaying && _currentParagraphs.Count > 0)
            _tts.Start(_currentParagraphs, _currentParagraphIndex);

        await Task.CompletedTask;
    }

    private bool TryMovePosition(int direction)
    {
        if (_currentParagraphs.Count == 0)
        {
            if (!MoveToReadableChapter(direction))
                return false;

            _currentParagraphIndex = direction > 0
                ? 0
                : _currentParagraphs.Count - 1;

            return true;
        }

        var nextIndex = _currentParagraphIndex + direction;

        if (nextIndex >= 0 && nextIndex < _currentParagraphs.Count)
        {
            _currentParagraphIndex = nextIndex;
            return true;
        }

        if (!MoveToReadableChapter(direction))
            return false;

        _currentParagraphIndex = direction > 0
            ? 0
            : _currentParagraphs.Count - 1;

        return true;
    }

    private bool MoveToReadableChapter(int direction)
    {
        if (Document == null || direction == 0)
            return false;

        var chapterIndex = _currentChapter + direction;

        while (chapterIndex >= 0 && chapterIndex < Document.Chapters.Count)
        {
            var paragraphs = Document.Chapters[chapterIndex].Paragraphs
                .Select(paragraph => string.Concat(
                    paragraph.Sentences.Select(sentence => sentence.Text)).Trim())
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .ToList();

            if (paragraphs.Count > 0)
            {
                _currentChapter = chapterIndex;
                _currentParagraphs.Clear();
                _currentParagraphs.AddRange(paragraphs);
                return true;
            }

            chapterIndex += direction;
        }

        return false;
    }

    private void OnParagraphStarted(int paragraphIndex)
    {
        if (paragraphIndex < 0 || paragraphIndex >= _currentParagraphs.Count)
            return;

        _currentParagraphIndex = paragraphIndex;
        QueueProgressSave();
        NotifyReaderChanged();
    }

    private void OnParagraphCompleted(int paragraphIndex)
    {
        if (paragraphIndex < 0 || paragraphIndex >= _currentParagraphs.Count)
            return;

        // Save the next paragraph as the resume point after this one finishes.
        _currentParagraphIndex = Math.Min(
            paragraphIndex + 1,
            _currentParagraphs.Count - 1);

        QueueProgressSave();
        NotifyReaderChanged();
    }

    private void OnPlaybackStateChanged()
    {
        OnPropertyChanged(nameof(PlayPauseText));
        OnPropertyChanged(nameof(PlaybackStatusText));
    }

    public async Task SaveProgressAsync()
    {
        if (_book == null)
            return;

        QueueProgressSave();
        await _pendingSave;
    }

    public void StopForNavigation()
    {
        _tts.Stop();
        QueueProgressSave();
    }

    private void QueueProgressSave()
    {
        if (_book == null)
            return;

        _book.LastChapterIndex = _currentChapter;
        _book.LastParagraphIndex = _currentParagraphIndex;
        _book.LastOpenedAt = DateTime.UtcNow;

        var previousSave = _pendingSave;
        _pendingSave = SaveAfterAsync(previousSave);
    }

    private async Task SaveAfterAsync(Task previousSave)
    {
        try
        {
            await previousSave;
            await _repository.UpdateAsync(_book);
        }
        catch (Exception ex)
        {
            _logger.Error("READER_PROGRESS", $"Could not save reading position: {ex}");
        }
    }

    private void NotifyReaderChanged()
    {
        OnPropertyChanged(nameof(CurrentChapterTitle));
        OnPropertyChanged(nameof(ChapterCounter));
        OnPropertyChanged(nameof(CurrentParagraphText));
        OnPropertyChanged(nameof(ProgressText));
        OnPropertyChanged(nameof(PlaybackProgress));
        OnPropertyChanged(nameof(Book));
    }

    private void NotifyPlaybackChanged()
    {
        OnPropertyChanged(nameof(PlayPauseText));
        OnPropertyChanged(nameof(PlaybackStatusText));
    }

    private bool SetField<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    public void Dispose()
    {
        _tts.ParagraphStarted -= OnParagraphStarted;
        _tts.ParagraphCompleted -= OnParagraphCompleted;
        _tts.PlaybackStateChanged -= OnPlaybackStateChanged;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
