#if ANDROID

using Android.App;
using Android.Content;
using BookReader.Logging;
using System;
using System.Threading.Tasks;

namespace BookReader.Services;

public class AndroidFolderPickerService
{
    private readonly Logger _logger;

    private TaskCompletionSource<Android.Net.Uri?>? _completion;


    public AndroidFolderPickerService(Logger logger)
    {
        _logger = logger;
    }


    public Task<Android.Net.Uri?> PickFolderAsync()
    {
        _completion =
            new TaskCompletionSource<Android.Net.Uri?>();


        var intent =
            new Intent(
                Intent.ActionOpenDocumentTree);


        intent.AddFlags(
            ActivityFlags.GrantReadUriPermission |
            ActivityFlags.GrantWriteUriPermission |
            ActivityFlags.GrantPersistableUriPermission);


        Platform.CurrentActivity!
            .StartActivityForResult(
                intent,
                9001);


        return _completion.Task;
    }



    public void OnActivityResult(Intent? data)
    {
        if (data?.Data == null)
        {
            _completion?
                .TrySetResult(null);

            return;
        }


        var uri =
            data.Data;

        _logger.Info(
    "FOLDER",
    $"RAW URI: {uri}");

        _logger.Info(
            "FOLDER",
            $"URI path: {uri.Path}");
        try
        {
            Platform.CurrentActivity!
                .ContentResolver!
                .TakePersistableUriPermission(
                    uri,
                    ActivityFlags.GrantReadUriPermission |
                    ActivityFlags.GrantWriteUriPermission);
        }
        catch (Exception ex)
        {
            _logger.Error(
                "FOLDER",
                ex.ToString());
        }


        _logger.Info(
            "FOLDER",
            $"Selected URI: {uri.ToString()}");


        _completion?
            .TrySetResult(uri);
    }
}

#endif