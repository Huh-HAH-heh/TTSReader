using BookReader.Models;
using BookReader.Repositories;
using BookReader.Services;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
//using static System.Net.Mime.MediaTypeNames;
using System.Text;
using System.Windows.Input;

namespace BookReader.ViewModels;

[QueryProperty(nameof(Book), "Book")]
public partial class TextViewModel 
{

    private readonly Fb2BookTextParser _textParser;
    public BookDocument? Document { get; private set; }
    private Book _book = null!;
    public TextViewModel(
        Fb2BookTextParser textParser
        )
    {
        _textParser = textParser;
        //_book = Book;
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    private string _text = string.Empty;
    public string Text
    {
        get => _text;
        set
        {
            _text = value;
            OnPropertyChanged();
        }
    }
    public Book Book
    {
        get => _book;

        set
        {
            _book = value;

            Document = _textParser.Parse(_book.FilePath);

            StringBuilder sb = new();

            foreach (var chapter in Document.Chapters)
            {
                if (!string.IsNullOrWhiteSpace(chapter.Title))
                {
                    sb.AppendLine(chapter.Title);
                    sb.AppendLine();
                }

                foreach (var paragraph in chapter.Paragraphs)
                {
                    foreach (var sentence in paragraph.Sentences)
                    {
                        sb.Append(sentence.Text);
                    }

                    sb.AppendLine();
                    sb.AppendLine();
                }
            }

            Text = sb.ToString();
        }
    }
}