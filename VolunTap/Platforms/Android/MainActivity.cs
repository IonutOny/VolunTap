using Android.App;
using Android.Content.PM;
using Android.OS;

namespace VolunTap
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Setez AdjustResize pentru tastatura
            if (Window != null)
            {
                Window.SetSoftInputMode(Android.Views.SoftInput.AdjustResize);
            }
        }
    }
}