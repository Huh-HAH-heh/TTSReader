using BookReader.Logging;
using BookReader.Models;
using BookReader.Repositories;
using BookReader.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookReader.ViewModels;

public class MainPageViewModelTextContentPaje : INotifyPropertyChanged
{
    private readonly BookRepository _repository;
    private readonly SettingsService _settings;
    private readonly FolderPickerService _folderPicker;
    private readonly LibraryImportService _libraryImportService;
    private readonly Logger _logger;

    private string _statusMessage = "Выберите папку с FB2-книгами.";
    private string _selectedFolderText = "Папка не выбрана";

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Book> Books { get; } = new();

    public ICommand AddDirectoryCommand { get; }
    public ICommand ImportCommand { get; }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetField(ref _statusMessage, value);
    }

    public string SelectedFolderText
    {
        get => _selectedFolderText;
        private set => SetField(ref _selectedFolderText, value);
    }

    public string BooksCountText => $"Книг в библиотеке: {Books.Count}";

    public MainPageViewModelTextContentPaje(
        BookRepository repository,
        SettingsService settings,
        FolderPickerService folderPicker,
        LibraryImportService libraryImportService,
        Logger logger)
    {
        _repository = repository;
        _settings = settings;
        _folderPicker = folderPicker;
        _libraryImportService = libraryImportService;
        _logger = logger;

        AddDirectoryCommand = new Command(async () => await AddDirectoryAsync());
        ImportCommand = new Command(async () => await ImportAsync());

        SelectedFolderText = _settings.LibraryUri ?? "Папка не выбрана";
    }

    public async Task LoadBooksAsync()
    {
        var books = await _repository.GetVisibleBooksAsync();

        Books.Clear();

        foreach (var book in books)
            Books.Add(book);

        OnPropertyChanged(nameof(BooksCountText));

        if (Books.Count == 0)
        {
            StatusMessage = string.IsNullOrWhiteSpace(_settings.LibraryUri)
                ? "Добавьте папку с FB2-книгами, чтобы начать."
                : "В выбранной папке пока не найдено книг.";
        }
        else
        {
            StatusMessage = "Библиотека готова к чтению.";
        }
    }

    private async Task AddDirectoryAsync()
    {
        try
        {
            var folder = await _folderPicker.PickFolderAsync();

            if (string.IsNullOrWhiteSpace(folder))
            {
                StatusMessage = "Выбор папки отменён.";
                return;
            }

            _settings.LibraryUri = folder;
            SelectedFolderText = folder;

            await ImportAsync();
        }
        catch (Exception ex)
        {
            _logger.Error("LIBRARY_UI", $"Folder selection failed: {ex}");
            StatusMessage = $"Не удалось выбрать папку: {ex.Message}";
        }
    }

    private async Task ImportAsync()
    {
        if (string.IsNullOrWhiteSpace(_settings.LibraryUri))
        {
            StatusMessage = "Сначала нажмите «Добавить папку».";
            return;
        }

        try
        {
            StatusMessage = "Импортируем книги…";

            await _libraryImportService.ImportAsync();

            var books = await _repository.GetVisibleBooksAsync();

            Books.Clear();

            foreach (var book in books)
                Books.Add(book);

            OnPropertyChanged(nameof(BooksCountText));

            StatusMessage = Books.Count == 0
                ? "FB2-книги в выбранной папке не найдены."
                : $"Импорт завершён. Книг в библиотеке: {Books.Count}.";
        }
        catch (Exception ex)
        {
            _logger.Error("LIBRARY_UI", $"Import failed: {ex}");
            StatusMessage = $"Ошибка импорта: {ex.Message}";
        }
    }

    private bool SetField<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
