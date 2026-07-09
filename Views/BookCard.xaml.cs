using BookReader.Models;

namespace BookReader.Views;

public partial class BookCard : ContentView
{
    public BookCard()
    {
        InitializeComponent();
    }

    private async void OnBookTapped(object sender, TappedEventArgs e)
    {
        var book = BindingContext as Book;

        if (book == null)
            return;

        //await Shell.Current.GoToAsync(nameof(ReaderPage));
        await Shell.Current.GoToAsync(
    nameof(ReaderPage),
    new Dictionary<string, object>
    {
        ["Book"] = book
    });
    }
}