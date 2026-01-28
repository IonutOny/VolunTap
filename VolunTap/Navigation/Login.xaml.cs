namespace VolunTap.Navigation;
using VolunTap.Resources.ReusableClasses;
using VolunTap.Services;
using System.Diagnostics;

public partial class Login : ContentPage
{
    public Login()
    {
        InitializeComponent();
        NavigationPage.SetHasNavigationBar(this, false);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        UsernameEntry.Text = string.Empty;
        PasswordEntry.Text = string.Empty;

        ErrorMessageEntry.IsVisible = false;
        ErrorMessageEntry.Text = string.Empty;
        UsernameBorder.Stroke = Colors.Black;
        PasswordBorder.Stroke = Colors.Black;

    }

    private void OnTextChanged(object sender, TextChangedEventArgs e)
    {
        LoginBtn.IsEnabled = !string.IsNullOrWhiteSpace(UsernameEntry.Text) &&
                             (!string.IsNullOrWhiteSpace(PasswordEntry.Text));
        if (LoginBtn.IsEnabled )
        {
            LoginBtn.TextColor = Colors.White;
        }
        else
        {
            LoginBtn.TextColor = Colors.Gray;
        }

        if (UsernameBorder.Stroke is SolidColorBrush culoareUser && culoareUser.Color == Colors.Red)
        {
            UsernameBorder.Stroke = Colors.Black;
            ErrorMessageEntry.IsVisible = false;
            ErrorMessageBorder.IsVisible = false;
        }

        if (PasswordBorder.Stroke is SolidColorBrush culoarePass && culoarePass.Color == Colors.Red)
        {
            PasswordBorder.Stroke = Colors.Black;
            ErrorMessageEntry.IsVisible = false;
            ErrorMessageBorder.IsVisible = false;
        }
    }

    private async void OnUsernameFocused(object sender, FocusEventArgs e)
    {
        await Task.Delay(200);

        // Mergem cu ecran-ul la urmatorul entry
        await MainScrollView.ScrollToAsync(PasswordEntry, ScrollToPosition.MakeVisible, true);

        if (UsernameBorder.Stroke is SolidColorBrush culoare && culoare.Color == Colors.Red)
        {
            UsernameBorder.Stroke = Colors.Black;
            PasswordBorder.Stroke = Colors.Black;
            ErrorMessageEntry.IsVisible = false;
            ErrorMessageBorder.IsVisible = false;
        }
    }

    private async void OnPasswordFocused(object sender, FocusEventArgs e)
    {
        await Task.Delay(200);

        // Mergem cu ecran-ul la butonul login
        await MainScrollView.ScrollToAsync(LoginBtn, ScrollToPosition.MakeVisible, true);
        if (PasswordBorder.Stroke is SolidColorBrush culoare && culoare.Color == Colors.Red)
        {
            PasswordBorder.Stroke = Colors.Black;
            UsernameBorder.Stroke = Colors.Black;
            ErrorMessageEntry.IsVisible = false;
            ErrorMessageBorder.IsVisible = false;
        }
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ErrorMessageEntry.IsVisible = false;
        ErrorMessageEntry.Text = string.Empty;

        string username = UsernameEntry.Text?.Trim() ?? string.Empty;
        string password = PasswordEntry.Text?.Trim() ?? string.Empty;

        var firebaseService = new FirebaseService();
        var user = await firebaseService.GetUserByUsernameAndPassword(username, password);

        if (user == null)
        {
            UsernameBorder.Stroke = Colors.Red;
            PasswordBorder.Stroke = Colors.Red;
            ErrorMessageEntry.Text = "Nume de utilizator sau parola incorecte.";
            ErrorMessageEntry.IsVisible = true;
            ErrorMessageBorder.IsVisible = true;
            return;
        }

        if (!user.IsActive)
        {
            await DisplayAlert("Cont inactiv", "Contul tau nu este activ. Te rugam sa confirmi email-ul.", "OK");
            await Shell.Current.GoToAsync($"///ConfirmRegisterPage?email={user.Email}");
            return;
        }

        // Seteaza UserSession
        UserSession.UserID = user.UserId;
        UserSession.Username = user.Username;
        UserSession.Email = user.Email;
        UserSession.Password = password;
        UserSession.Role = user.Role;

        // Incarca profilul
        await UserSessionProfile.LoadProfile(user.UserId);

        var authService = new AuthService();
        if (!authService.IsProfileCompleted())
        {
            await DisplayAlert("Profil incomplet", "Profilul tau este incomplet. Te rugam sa il completezi.", "OK");
            await Shell.Current.GoToAsync("//ContulMeuPage");
            return;
        }

        await Shell.Current.GoToAsync("//AboutUsPage");
    }



    private async void RegisterAccount(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///RegisterPage");
    }

    private async void RecoverPassword(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///PasswordRecoveryPage");
    }

}
