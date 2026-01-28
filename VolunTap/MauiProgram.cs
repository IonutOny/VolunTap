using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;
using CommunityToolkit.Maui;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;
using Camera.MAUI;

namespace VolunTap
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseBarcodeReader()
                .UseMauiCameraView()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Lato-Regular.ttf", "LatoRegular");
                    fonts.AddFont("Lato-Bold.ttf", "LatoBold");
                });


            EntryHandler.Mapper.AppendToMapping("CustomEntrySettings", (handler, view) =>
            {
#if ANDROID
                        if (handler.PlatformView != null)
                        {
                            // Eliminam underline-ul
                            handler.PlatformView.BackgroundTintList =
                                Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);

                            if (Android.OS.Build.VERSION.SdkInt < Android.OS.BuildVersionCodes.O)
                            {
                                handler.PlatformView.SetRawInputType(Android.Text.InputTypes.TextFlagNoSuggestions
                                                                     | Android.Text.InputTypes.ClassText);
                            }
                            // Fallback suplimentar pentru a preveni comportamentul implicit
                                handler.PlatformView.SetRawInputType(Android.Text.InputTypes.TextFlagNoSuggestions
                                                                     | Android.Text.InputTypes.ClassText);
                        }
#endif


            });

            DatePickerHandler.Mapper.AppendToMapping("CustomDatePickerSettings", (handler, view) =>
            {
#if ANDROID
                if (handler.PlatformView != null)
                {
                    // Eliminam underline-ul
                    handler.PlatformView.BackgroundTintList =
                        Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
                }
#endif
            });

            PickerHandler.Mapper.AppendToMapping("CustomPickerSettings", (handler, view) =>
            {
#if ANDROID
                if (handler.PlatformView != null)
                {
                    // Eliminam underline-ul
                    handler.PlatformView.BackgroundTintList =
                        Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
                }
#endif
            });

            EditorHandler.Mapper.AppendToMapping("CustomEditorSettings", (handler, view) =>
            {
#if ANDROID
                if (handler.PlatformView != null)
                {
                    // Eliminam underline-ul
                    handler.PlatformView.BackgroundTintList =
                        Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
                    
                    // Dezactivam spellcheck-ul
                    //handler.PlatformView.InputType = Android.Text.InputTypes.ClassText | Android.Text.InputTypes.TextFlagNoSuggestions;
                }
#endif
            });


            //                EntryHandler.Mapper.AppendToMapping("CustomEntrySettings", (handler, view) =>
            //            {
            //                if (View is BorderlessEntry)
            //                {
            //#if ANDROID
            //                    HandlerAttribute.PlatformView.Background = null;
            //                    HandlerAttribute.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);

            //#endif
            //                }
            //            });



#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
