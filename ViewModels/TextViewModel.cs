using BookReader.Models;
using BookReader.Services;
using BookReader.TTS;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookReader.ViewModels;

[QueryProperty(nameof(Book), "Book")]
public partial class TextViewModel : INotifyPropertyChanged
{
    private readonly Fb2BookTextParser _textParser;
    private readonly AndroidTtsService _tts;
    private Book _book = null!;
    private int _currentChapter;

    public event PropertyChangedEventHandler? PropertyChanged;

    public BookDocument? Document { get; private set; }

    public ICommand StopTtsCommand { get; }
    public ICommand StartTtsCommand { get; }

    public ObservableCollection<ReaderBlock> Blocks { get; } = new();

    public Book Book
    {
        get => _book;
        set
        {
            if (value == null)
                return;

            _book = value;
            OnPropertyChanged();
            LoadBook();
        }
    }

    public int CurrentChapter
    {
        get => _currentChapter;
        set
        {
            if (Document == null ||
                value < 0 ||
                value >= Document.Chapters.Count ||
                value == _currentChapter)
            {
                return;
            }

            _currentChapter = value;

            OnPropertyChanged();
            OnPropertyChanged(nameof(CurrentText));
            OnPropertyChanged(nameof(CurrentChapterTitle));
            OnPropertyChanged(nameof(ChapterNumber));

            RebuildBlocks();
        }
    }

    public string CurrentChapterTitle
    {
        get
        {
            if (Document == null ||
                _currentChapter < 0 ||
                _currentChapter >= Document.Chapters.Count)
            {
                return string.Empty;
            }

            var title = Document.Chapters[_currentChapter].Title;

            return string.IsNullOrWhiteSpace(title)
                ? $"Глава {_currentChapter + 1}"
                : title;
        }
    }

    public int ChapterNumber => _currentChapter + 1;

    public string CurrentText
    {
        get
        {
            if (Document == null ||
                _currentChapter < 0 ||
                _currentChapter >= Document.Chapters.Count)
            {
                return string.Empty;
            }

            var chapter = Document.Chapters[_currentChapter];

            return string.Join(
                "\n\n",
                chapter.Paragraphs.Select(paragraph =>
                    string.Concat(paragraph.Sentences.Select(sentence => sentence.Text))));
        }
    }

    public TextViewModel(
        Fb2BookTextParser textParser,
        AndroidTtsService tts)
    {
        _textParser = textParser;
        _tts = tts;

        StartTtsCommand = new Command(StartTts);
        StopTtsCommand = new Command(_tts.Stop);
    }

    private void LoadBook()
    {
        Document = _textParser.Parse(_book.FilePath);
        OnPropertyChanged(nameof(Document));

        _currentChapter = 0;
        OnPropertyChanged(nameof(CurrentChapter));
        OnPropertyChanged(nameof(CurrentText));
        OnPropertyChanged(nameof(CurrentChapterTitle));
        OnPropertyChanged(nameof(ChapterNumber));

        RebuildBlocks();

        System.Diagnostics.Debug.WriteLine(
            $"Глав загружено: {Document.Chapters.Count}");
    }

    private void RebuildBlocks()
    {
        Blocks.Clear();

        if (Document == null ||
            _currentChapter < 0 ||
            _currentChapter >= Document.Chapters.Count)
        {
            return;
        }

        var chapter = Document.Chapters[_currentChapter];

        foreach (var paragraph in chapter.Paragraphs)
        {
            var text = string.Concat(
                paragraph.Sentences.Select(sentence => sentence.Text));

            if (string.IsNullOrWhiteSpace(text))
                continue;

            Blocks.Add(new ReaderBlock
            {
                Index = Blocks.Count,
                ChapterIndex = _currentChapter,
                ChapterTitle = chapter.Title,
                Text = text
            });
        }
    }

    public void NextChapter()
    {
        if (Document != null &&
            _currentChapter < Document.Chapters.Count - 1)
        {
            CurrentChapter = _currentChapter + 1;
        }
    }

    public void PreviousChapter()
    {
        if (_currentChapter > 0)
            CurrentChapter = _currentChapter - 1;
    }

    private void StartTts()
    {
        if (Document == null ||
            _currentChapter < 0 ||
            _currentChapter >= Document.Chapters.Count)
        {
            return;
        }

        _tts.Stop();

        var chapter = Document.Chapters[_currentChapter];
        var paragraphs = chapter.Paragraphs.Select(paragraph =>
            string.Concat(paragraph.Sentences.Select(sentence => sentence.Text)));

        _tts.Start(paragraphs);
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(name));
    }
}
