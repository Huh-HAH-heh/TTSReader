
using Bookreader;
using BookReader.Logging;
using BookReader.Services;

namespace BookReader;

public partial class App : Application
{
    private readonly DatabaseService _database;
    private readonly Logger _logger;


    public App(
        AppShell shell,
        DatabaseService database,
        Logger logger)
    {
        InitializeComponent();

        _database = database;
        _logger = logger;

        MainPage = shell;
        // Регистрация маршрута страницы для Shell-навигации.
        // После этого страницу можно открыть через:
        // Shell.Current.GoToAsync(nameof(Views.ReaderPage))
        //
        // Связь:
        // "ReaderPage" → Views.ReaderPage
        //
        // MAUI будет знать, какой класс страницы создать
        // при переходе по этому маршруту.
        Routing.RegisterRoute(nameof(Views.ReaderPage), typeof(Views.ReaderPage));

    }


    protected override async void OnStart()
    {
        base.OnStart();

        await InitializeAsync();
    }


    private async Task InitializeAsync()
    {
        try
        {
            _logger.Info(
                "APP",
                "Initialization started");


            await _database.InitializeAsync();


            _logger.Info(
                "DB",
                "Database initialized");
        }
        catch (Exception ex)
        {
            _logger.Error(
                "APP_INIT_ERROR",
                ex.ToString());
        }
    }
}