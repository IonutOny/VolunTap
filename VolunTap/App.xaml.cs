using VolunTap.Navigation;

namespace VolunTap
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            if (Application.Current != null)
            {
                Application.Current.UserAppTheme = AppTheme.Light;
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());

            window.Dispatcher.Dispatch(async () =>
            {
                await Shell.Current.GoToAsync("///LoginPage");
            });

            return window;
        }

    }
}
