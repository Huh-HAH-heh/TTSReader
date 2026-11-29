using BookReader.Logging;
using BookReader.ViewModels;

namespace BookReader;

public partial class MainPage : ContentPage
{
    private readonly MainPageViewModelTextContentPaje _viewModel;
    private readonly Logger _logger;

    public MainPage(
        MainPageViewModelTextContentPaje viewModel,
        Logger logger)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _logger = logger;

        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await _viewModel.LoadBooksAsync();
        }
        catch (Exception ex)
        {
            // A database failure must be logged, not escape from this async-void lifecycle callback.
            _logger.Error("MAIN_PAGE", $"Failed to load books: {ex}");
        }
    }
}
