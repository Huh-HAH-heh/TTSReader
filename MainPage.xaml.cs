using BookReader.ViewModels;

namespace BookReader;

public partial class MainPage : ContentPage
{
    private readonly MainPageViewModelTextContentPaje _viewModel;

    public MainPage(MainPageViewModelTextContentPaje viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;

        BindingContext = _viewModel;
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadBooksAsync();
    }
}