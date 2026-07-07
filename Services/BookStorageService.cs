//using Bookreader;
//using BookReader.Logging;
//public class BookStorageService
//{
//    private readonly StorageService _storage;
//    private readonly Logger _logger;

//    public BookStorageService(
//        StorageService storage,
//        Logger logger)
//    {
//        _storage = storage;
//        _logger = logger;
//    }

//    public async Task CopyAsync(IEnumerable<string> files)
//    {
//        foreach (var sourceFile in files)
//        {
//            var destinationFile = Path.Combine(
//                _storage.BooksFolder,
//                Path.GetFileName(sourceFile));

//            if (File.Exists(destinationFile))
//            {
//                _logger.Info("COPY", $"Skip: {Path.GetFileName(sourceFile)}");
//                continue;
//            }

//            File.Copy(sourceFile, destinationFile);

//            _logger.Info("COPY", $"Copied: {Path.GetFileName(sourceFile)}");
//        }

//        await Task.CompletedTask;
//    }
//}
using Bookreader;
using BookReader.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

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
        {
            _logger.Error(
                "COPY",
                "Empty URI");

            return;
        }


        var uri = Android.Net.Uri.Parse(uriString);


        if (uri == null)
        {
            _logger.Error(
                "COPY",
                "Invalid URI");

            return;
        }


        await CopyFolderAsync(
            uri,
            uri);
    }



    private async Task CopyFolderAsync(Android.Net.Uri treeUri,Android.Net.Uri folderUri)    {
        string documentId;

        if (folderUri.ToString().Contains("/tree/"))
        {
            documentId =
                Android.Provider.DocumentsContract
                .GetTreeDocumentId(folderUri);
        }
        else
        {
            documentId =
                Android.Provider.DocumentsContract
                .GetDocumentId(folderUri);
        }


        _logger.Info(
            "COPY",
            $"Reading folder: {documentId}");


        var childrenUri =
            Android.Provider.DocumentsContract
            .BuildChildDocumentsUriUsingTree(
                treeUri,
                documentId);



        using var cursor =
            Android.App.Application.Context
            .ContentResolver?
            .Query(
                childrenUri,
                null,
                null,
                null,
                null);


        if (cursor == null)
        {
            _logger.Error(
                "COPY",
                "Cursor is null");

            return;
        }



        var nameIndex =
            cursor.GetColumnIndex(
                Android.Provider.DocumentsContract.Document.ColumnDisplayName);


        var mimeIndex =
            cursor.GetColumnIndex(
                Android.Provider.DocumentsContract.Document.ColumnMimeType);


        var idIndex =
            cursor.GetColumnIndex(
                Android.Provider.DocumentsContract.Document.ColumnDocumentId);



        while (cursor.MoveToNext())
        {
            var name =
                cursor.GetString(nameIndex);


            var mime =
                cursor.GetString(mimeIndex);


            var id =
                cursor.GetString(idIndex);



            var childUri =
                Android.Provider.DocumentsContract
                .BuildDocumentUriUsingTree(
                    treeUri,
                    id);



            if (mime ==
                Android.Provider.DocumentsContract.Document.MimeTypeDir)
            {
                await CopyFolderAsync(
                    treeUri,
                    childUri);

                continue;
            }



            if (!name.EndsWith(
                ".fb2",
                StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }



            await CopyFileAsync(
                childUri,
                name);
        }
    }



    private async Task CopyFileAsync(
        Android.Net.Uri uri,
        string fileName)
    {
        var destination =
            Path.Combine(
                _storage.BooksFolder,
                fileName);



        if (File.Exists(destination))
        {
            _logger.Info(
                "COPY",
                $"Skip existing: {fileName}");

            return;
        }



        using var input =
            Android.App.Application.Context
            .ContentResolver?
            .OpenInputStream(uri);



        if (input == null)
        {
            _logger.Error(
                "COPY",
                $"Cannot open: {fileName}");

            return;
        }



        using var output =
            File.Create(destination);



        await input.CopyToAsync(output);



        _logger.Info(
            "COPY",
            $"Copied: {fileName}");
    }


#else


    public async Task CopyFromUriAsync(string uriString)
    {
        await Task.CompletedTask;


        _logger.Info(
            "COPY",
            "CopyFromUriAsync is available only on Android.");
    }


#endif



    public async Task CopyAsync(
        IEnumerable<string> files)
    {
        foreach (var sourceFile in files)
        {
            var destination =
                Path.Combine(
                    _storage.BooksFolder,
                    Path.GetFileName(sourceFile));


            if (File.Exists(destination))
            {
                _logger.Info(
                    "COPY",
                    $"Skip existing: {sourceFile}");

                continue;
            }


            File.Copy(
                sourceFile,
                destination);



            _logger.Info(
                "COPY",
                $"Copied: {sourceFile}");
        }


        await Task.CompletedTask;
    }
}