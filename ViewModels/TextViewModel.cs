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
    public event PropertyChangedEventHandler? PropertyChanged;


    public BookDocument? Document { get; private set; }


    private Book _book = null!;


    private int _currentChapter;


    public TextViewModel(Fb2BookTextParser textParser, AndroidTtsService tts)
    {
        _textParser = textParser;
        _tts = tts;
        StartTtsCommand = new Command(StartTts);
        StopTtsCommand = new Command(_tts.Stop);
    }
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
            if (Document == null)
                return;

            if (value < 0 || value >= Document.Chapters.Count)
                return;


            _currentChapter = value;


            OnPropertyChanged(nameof(CurrentText));
            OnPropertyChanged(nameof(CurrentChapterTitle));
            OnPropertyChanged(nameof(ChapterNumber));
        }
    }



    public string CurrentChapterTitle
    {
        get
        {
            if (Document == null)
                return "";

            var title = Document.Chapters[CurrentChapter].Title;

            return string.IsNullOrWhiteSpace(title)
                ? $"Глава {CurrentChapter + 1}"
                : title;
        }
    }



    public int ChapterNumber =>
        CurrentChapter + 1;



    public string CurrentText
    {
        get
        {
            if (Document == null)
                return "";


            var chapter = Document.Chapters[CurrentChapter];


            return string.Join(
                "\n\n",
                chapter.Paragraphs.Select(p =>
                    string.Concat(
                        p.Sentences.Select(s => s.Text)
                    ))
            );
        }
    }




    private void LoadBook()
    {
        Document = _textParser.Parse(_book.FilePath);


        CurrentChapter = 0;


        OnPropertyChanged(nameof(CurrentText));
        OnPropertyChanged(nameof(CurrentChapterTitle));


        System.Diagnostics.Debug.WriteLine(
            $"Глав загружено: {Document.Chapters.Count}");
    }




    public void NextChapter()
    {
        if (Document == null)
            return;


        if (CurrentChapter < Document.Chapters.Count - 1)
            CurrentChapter++;
    }



    public void PreviousChapter()
    {
        if (CurrentChapter > 0)
            CurrentChapter--;
    }



    private void OnPropertyChanged(
        [CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(name));
    }
    private void StartTts()
    {
        if (Document == null)
            return;

        _tts.Stop();

        var chapter = Document.Chapters[CurrentChapter];

        var paragraphs = chapter.Paragraphs
            .Select(p => string.Concat(
                p.Sentences.Select(s => s.Text)));

        _tts.Start(paragraphs);
    }
}