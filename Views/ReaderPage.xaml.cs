using BookReader.Models;
using BookReader.ViewModels;

namespace BookReader.Views;

public partial class ReaderPage : ContentPage, IQueryAttributable
{
    private readonly TextViewModel _viewModel;

    public ReaderPage(TextViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Book", out var value) &&
            value is Book book)
        {
            Title = book.Title;
            _viewModel.Book = book;
        }
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();

        _viewModel.StopForNavigation();
        await _viewModel.SaveProgressAsync();
        _viewModel.Dispose();
    }
}
