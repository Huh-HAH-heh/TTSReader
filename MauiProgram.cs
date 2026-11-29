using Bookreader;
using BookReader.Logging;
using BookReader.Repositories;
using BookReader.Services;
using BookReader.TTS;
using BookReader.ViewModels;
using BookReader.Views;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace BookReader
{
    public static class MauiProgram
    {
        public static IServiceProvider Services { get; private set; } = null!;

        public static MauiApp CreateMauiApp()
        {
            // sqlite-net-pcl uses SQLitePCLRaw.bundle_green.
            // Register its native SQLite provider before creating or using any connection.
            SQLitePCL.Batteries_V2.Init();

            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<StorageService>();
            builder.Services.AddSingleton<SettingsService>();
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<BookRepository>();
            builder.Services.AddSingleton<Logger>();
            builder.Services.AddSingleton<SeedService>();

            builder.Services.AddSingleton<BookFinderService>();
            builder.Services.AddSingleton<BookStorageService>();
            builder.Services.AddSingleton<Fb2Parser>();
            builder.Services.AddSingleton<Fb2CoverExtractor>();
            builder.Services.AddSingleton<ImportService>();
            builder.Services.AddSingleton<LibraryImportService>();
            builder.Services.AddSingleton<Fb2BookTextParser>();

            builder.Services.AddSingleton<AndroidTtsService>();
            builder.Services.AddSingleton<FolderPickerService>();

#if ANDROID
            builder.Services.AddSingleton<AndroidFolderPickerService>();
#endif

            builder.Services.AddTransient<TextViewModel>();
            builder.Services.AddSingleton<MainPageViewModelTextContentPaje>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<ReaderPage>();
            builder.Services.AddSingleton<AppShell>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();
            Services = app.Services;

            return app;
        }
    }
}