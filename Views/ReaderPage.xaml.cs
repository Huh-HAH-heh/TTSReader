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



    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {

        if (query.TryGetValue("Book", out var value)
            && value is Book book)
        {
            Title = book.Title;

            _viewModel.Book = book;
        }

    }




    private void NextClicked(
        object sender,
        EventArgs e)
    {
        _viewModel.NextChapter();
    }



    private void PrevClicked(
        object sender,
        EventArgs e)
    {
        _viewModel.PreviousChapter();
    }

}