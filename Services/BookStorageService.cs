using Bookreader;
using BookReader.Logging;

namespace BookReader.Services;

public class BookStorageService
{
    private readonly StorageService _storage;
    private readonly Logger _logger;

    public BookStorageService(
        StorageService storage,
        Logger logger)
    {
        _storage = storage;
        _logger = logger;
    }

#if ANDROID
    public async Task CopyFromUriAsync(string uriString)
    {
        if (string.IsNullOrWhiteSpace(uriString))
            throw new ArgumentException("Folder URI is empty.", nameof(uriString));

        var uri = Android.Net.Uri.Parse(uriString)
            ?? throw new ArgumentException("Folder URI is invalid.", nameof(uriString));

        await CopyFolderAsync(uri, uri);
    }

    private async Task CopyFolderAsync(
        Android.Net.Uri treeUri,
        Android.Net.Uri folderUri)
    {
        var documentId = folderUri.ToString().Contains("/tree/")
            ? Android.Provider.DocumentsContract.GetTreeDocumentId(folderUri)
            : Android.Provider.DocumentsContract.GetDocumentId(folderUri);

        var childrenUri = Android.Provider.DocumentsContract
            .BuildChildDocumentsUriUsingTree(treeUri, documentId);

        using var cursor = Android.App.Application.Context
            .ContentResolver?
            .Query(childrenUri, null, null, null, null);

        if (cursor == null)
        {
            _logger.Warn("COPY", $"Could not read folder: {documentId}");
            return;
        }

        var nameIndex = cursor.GetColumnIndex(
            Android.Provider.DocumentsContract.Document.ColumnDisplayName);
        var mimeIndex = cursor.GetColumnIndex(
            Android.Provider.DocumentsContract.Document.ColumnMimeType);
        var idIndex = cursor.GetColumnIndex(
            Android.Provider.DocumentsContract.Document.ColumnDocumentId);

        while (cursor.MoveToNext())
        {
            var name = cursor.GetString(nameIndex);
            var mime = cursor.GetString(mimeIndex);
            var id = cursor.GetString(idIndex);

            var childUri = Android.Provider.DocumentsContract
                .BuildDocumentUriUsingTree(treeUri, id);

            if (mime == Android.Provider.DocumentsContract.Document.MimeTypeDir)
            {
                await CopyFolderAsync(treeUri, childUri);
                continue;
            }

            if (!name.EndsWith(".fb2", StringComparison.OrdinalIgnoreCase))
                continue;

            await CopyAndroidFileAsync(childUri, name);
        }
    }

    private async Task CopyAndroidFileAsync(
        Android.Net.Uri uri,
        string fileName)
    {
        var safeName = Path.GetFileName(fileName);

        if (string.IsNullOrWhiteSpace(safeName))
            return;

        var destination = Path.Combine(_storage.BooksFolder, safeName);

        if (File.Exists(destination))
        {
            _logger.Info("COPY", $"Skip existing: {safeName}");
            return;
        }

        using var input = Android.App.Application.Context
            .ContentResolver?
            .OpenInputStream(uri);

        if (input == null)
        {
            _logger.Warn("COPY", $"Cannot open: {safeName}");
            return;
        }

        await using var output = new FileStream(
            destination,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            131072,
            useAsync: true);

        await input.CopyToAsync(output);
        _logger.Info("COPY", $"Copied: {safeName}");
    }
#endif

    // Desktop folder import. Keep relative paths so equal filenames in
    // different subfolders do not overwrite each other.
    public async Task<int> CopyFromFolderAsync(string sourceFolder)
    {
        if (string.IsNullOrWhiteSpace(sourceFolder))
            throw new ArgumentException("Source folder is empty.", nameof(sourceFolder));

        var sourceRoot = Path.GetFullPath(sourceFolder);

        if (!Directory.Exists(sourceRoot))
            throw new DirectoryNotFoundException($"Library folder not found: {sourceRoot}");

        var destinationRoot = Path.GetFullPath(_storage.BooksFolder);
        Directory.CreateDirectory(destinationRoot);

        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        var copied = 0;
        var skipped = 0;

        foreach (var sourceFile in Directory.EnumerateFiles(
                     sourceRoot,
                     "*",
                     SearchOption.AllDirectories))
        {
            if (!sourceFile.EndsWith(".fb2", StringComparison.OrdinalIgnoreCase))
                continue;

            var fullSourceFile = Path.GetFullPath(sourceFile);
            var relativePath = Path.GetRelativePath(sourceRoot, fullSourceFile);
            var destinationFile = Path.GetFullPath(
                Path.Combine(destinationRoot, relativePath));

            // The selected folder may already be the application's Books folder.
            if (string.Equals(fullSourceFile, destinationFile, comparison))
            {
                skipped++;
                continue;
            }

            if (File.Exists(destinationFile))
            {
                skipped++;
                continue;
            }

            var destinationDirectory = Path.GetDirectoryName(destinationFile);

            if (string.IsNullOrWhiteSpace(destinationDirectory))
                continue;

            Directory.CreateDirectory(destinationDirectory);

            try
            {
                await using var input = new FileStream(
                    fullSourceFile,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read,
                    131072,
                    useAsync: true);

                await using var output = new FileStream(
                    destinationFile,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    131072,
                    useAsync: true);

                await input.CopyToAsync(output);
                copied++;
            }
            catch (IOException) when (File.Exists(destinationFile))
            {
                skipped++;
            }

            _logger.Info("COPY", $"Copied: {relativePath}");
        }

        _logger.Info(
            "COPY",
            $"Folder copy finished. Copied: {copied}, skipped: {skipped}");

        return copied;
    }

    public async Task CopyAsync(IEnumerable<string> files)
    {
        foreach (var sourceFile in files)
        {
            var destination = Path.Combine(
                _storage.BooksFolder,
                Path.GetFileName(sourceFile));

            if (File.Exists(destination))
            {
                _logger.Info("COPY", $"Skip existing: {sourceFile}");
                continue;
            }

            await using var input = new FileStream(
                sourceFile,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                131072,
                useAsync: true);

            await using var output = new FileStream(
                destination,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                131072,
                useAsync: true);

            await input.CopyToAsync(output);
            _logger.Info("COPY", $"Copied: {sourceFile}");
        }
    }
}
