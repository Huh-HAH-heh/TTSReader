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
        if (BindingContext is not Book book)
            return;

        var shell = Shell.Current;

        if (shell == null)
        {
            System.Diagnostics.Debug.WriteLine(
                "Cannot open book: Shell is not available.");

            return;
        }

        try
        {
            await shell.GoToAsync(
                nameof(ReaderPage),
                new Dictionary<string, object>
                {
                    ["Book"] = book
                });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Failed to open '{book.Title}': {ex}");
        }
    }
}
