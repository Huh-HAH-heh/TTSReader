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
            await ShowNavigationErrorAsync("Навигация приложения ещё не готова.");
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

            await ShowNavigationErrorAsync(ex.Message);
        }
    }

    private static async Task ShowNavigationErrorAsync(string message)
    {
        var page = Microsoft.Maui.Controls.Application.Current?
            .Windows.FirstOrDefault()?.Page;

        if (page != null)
            await page.DisplayAlert("Не удалось открыть книгу", message, "OK");
    }
}
