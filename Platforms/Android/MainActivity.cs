using Android.App;
using Android.Content;
using Android.Content.PM;
using BookReader.Services;

namespace BookReader;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnActivityResult(
        int requestCode,
        Result resultCode,
        Intent? data)
    {
        base.OnActivityResult(
            requestCode,
            resultCode,
            data);


        if (requestCode == 9001)
        {
            var picker =
                MauiProgram.Services
                .GetService<AndroidFolderPickerService>();

            picker?.OnActivityResult(data);
        }
    }
}