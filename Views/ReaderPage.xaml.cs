using BookReader.Models;
using BookReader.ViewModels;

namespace BookReader.Views;

public partial class ReaderPage : ContentPage, IQueryAttributable
{
    private readonly TextViewModel _viewModel;
    public ReaderPage(TextViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = _viewModel = viewModel;

    }
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Book", out var value) && value is Book book)
        {
            _viewModel.Book = book;
        }
    }

}