using System.Diagnostics;
using VolunTap.Resources.ReusableClasses;

namespace VolunTap;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("LoginPage", typeof(Navigation.Login));
        Routing.RegisterRoute("RegisterPage", typeof(Navigation.Register));
        Routing.RegisterRoute("ConfirmRegisterPage", typeof(Navigation.ConfirmRegister));
        Routing.RegisterRoute("PasswordRecoveryPage", typeof(Navigation.PasswordRecovery));
        Routing.RegisterRoute("AdminAwaitingUsersPage", typeof(Navigation.AdminAwaitingUsersPage));
        Routing.RegisterRoute("CreareEvenimentPage", typeof(Navigation.CreareEveniment));
        Routing.RegisterRoute("EventDetailsPage", typeof(Navigation.EventDetailsPage));
        Routing.RegisterRoute("ModificaEvenimentPage", typeof(Navigation.ModificaEveniment));
    }
    protected override async void OnNavigating(ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);

        if (UserSession.UserID > 0 &&
            (string.IsNullOrWhiteSpace(UserSessionProfile.FirstName) ||
             string.IsNullOrWhiteSpace(UserSessionProfile.LastName) ||
             (UserSessionProfile.BirthDate == new DateTime(1950, 1, 1)) ||
             string.IsNullOrWhiteSpace(UserSessionProfile.Gender)))
        {
            // Permitem doar navigarea catre ContulMeuPage
            if (!args.Target.Location.OriginalString.Contains("//ContulMeuPage"))
            {
                args.Cancel();
                await DisplayAlert("Profil incomplet", "Te rugăm să completezi profilul înainte de a accesa alte secțiuni.", "OK");
                await Shell.Current.GoToAsync("//ContulMeuPage");
            }
        }
    }

}
