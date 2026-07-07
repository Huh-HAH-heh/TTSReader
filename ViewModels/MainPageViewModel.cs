using BookReader.Models;
using BookReader.Repositories;
using System.Collections.ObjectModel;

namespace BookReader.ViewModels;

public class MainPageViewModel
{
    private readonly BookRepository _repository;
    public bool IsLoading { get; private set; }
    public ObservableCollection<Book> Books { get; } = new();

    public MainPageViewModel(BookRepository repository)
    {
        _repository = repository;
    }


    public async Task LoadBooksAsync()
    {
        IsLoading = true;

        try
        {
            Books.Clear();

            var books = await _repository.GetVisibleBooksAsync();

            foreach (var book in books)
            {
                Books.Add(book);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
}