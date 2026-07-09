using BookReader.Models;
using BookReader.Repositories;
using BookReader.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace BookReader.ViewModels;

public class MainPageViewModelTextContentPaje
{
    private readonly BookRepository _repository;
    private readonly SettingsService _settings;
    private readonly FolderPickerService _folderPicker;
    private readonly LibraryImportService _libraryImportService;


    public ObservableCollection<Book> Books { get; } = new();


    public ICommand AddDirectoryCommand { get; }
    public ICommand ImportCommand { get; }


    public MainPageViewModelTextContentPaje(
        BookRepository repository,
        SettingsService settings,
        FolderPickerService folderPicker,
        LibraryImportService libraryImportService)
    {
        _repository = repository;
        _settings = settings;
        _folderPicker = folderPicker;
        _libraryImportService = libraryImportService;


        AddDirectoryCommand = new Command(
            async () => await AddDirectoryAsync());


        ImportCommand = new Command(
            async () => await ImportAsync());
    }


    public async Task LoadBooksAsync()
    {
        Books.Clear();

        var books = await _repository.GetVisibleBooksAsync();

        foreach (var book in books)
        {
            Books.Add(book);
        }
    }


    private async Task AddDirectoryAsync()
    {
        var folder = await _folderPicker.PickFolderAsync();

        if (folder == null)
            return;


        _settings.LibraryUri = folder.ToString();


        await ImportAsync();
    }


    private async Task ImportAsync()
    {
        await _libraryImportService.ImportAsync();

        await LoadBooksAsync();
    }
}