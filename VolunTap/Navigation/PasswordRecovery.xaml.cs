using System.Text.RegularExpressions;
using VolunTap.Resources.ReusableClasses;
using VolunTap.Services;

namespace VolunTap.Navigation;

public partial class PasswordRecovery : ContentPage
{
	public PasswordRecovery()
	{
		InitializeComponent();
		NavigationPage.SetHasNavigationBar(this, false);
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        EmailSection.IsVisible = true;
        ResetSection.IsVisible = false;
        RecEmailEntry.Text = string.Empty;
        CodeEntry.Text = string.Empty;
        NewPasswordEntry.Text = string.Empty;
        ConfirmPasswordEntry.Text = string.Empty;

    }
    protected override bool OnBackButtonPressed()
    {
        // Afisam un popup de confirmare
        Dispatcher.Dispatch(async () =>
        {
            bool result = await DisplayAlert(
                "Confirmare",
                "Vrei sa iesi din pagina de recuperare a parolei?",
                "Da",
                "Nu"
            );

            if (result)
            {
                // Navigam inapoi (ne intoarcem la pagina Login)
                await Shell.Current.GoToAsync("///LoginPage");
            }
        });

        // Previne comportamentul implicit de back
        return true;
    }

    private void OnVerificationCodeTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = sender as Entry;

        // Eliminam caracterele non-numerice
        if (entry?.Text != null && !Regex.IsMatch(entry.Text, @"^\d*$"))
        {
            entry.Text = Regex.Replace(entry.Text, @"\D", "");
        }

        // Limitam la 6 caractere
        if (entry is { Text: { Length: > 6 } })
        {
            entry.Text = entry.Text.Substring(0, 6);
        }

    }

    private string currentEmail = string.Empty;

    private async void OnRecoverClicked(object sender, EventArgs e)
    {
        string email = RecEmailEntry.Text.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(email))
        {
            await DisplayAlert("Eroare", "Introduceti un email.", "OK");
            return;
        }

        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            await DisplayAlert("Eroare", "Email invalid.", "OK");
            return;
        }

        var firebase = new FirebaseService();

        if (!await firebase.IsEmailRegistered(email))
        {
            await DisplayAlert("Eroare", "Emailul nu este asociat niciunui cont.", "OK");
            return;
        }

        string code = ActivationCodeGenerator.Generate();
        await firebase.SaveRecoveryCodeAsync(email, code);

        var emailSettings = AppConfig.GetEmailSettings();
        var emailService = new EmailService(
            emailSettings.SmtpServer,
            emailSettings.SmtpPort,
            emailSettings.SenderEmail,
            emailSettings.SenderPassword
        );

        await emailService.SendVerificationEmail(email, code);

        currentEmail = email;
        EmailSection.IsVisible = false;
        ResetSection.IsVisible = true;

        await DisplayAlert("Succes", "Ti-am trimis un cod pe email.", "OK");
    }

    private async void OnResetPasswordClicked(object sender, EventArgs e)
    {
        string code = CodeEntry.Text?.Trim() ?? "";
        string pass = NewPasswordEntry.Text?.Trim() ?? "";
        string confirm = ConfirmPasswordEntry.Text?.Trim() ?? "";

        var reg = new RegisterService();

        if (!reg.ValidatePassword(pass))
        {
            await DisplayAlert("Eroare", "Parola nu respecta regulile.", "OK");
            return;
        }

        if (pass != confirm)
        {
            await DisplayAlert("Eroare", "Parolele nu se potrivesc.", "OK");
            return;
        }

        var firebase = new FirebaseService();

        if (!await firebase.IsValidRecoveryCode(currentEmail, code))
        {
            await DisplayAlert("Eroare", "Cod invalid sau expirat.", "OK");
            return;
        }

        await firebase.ResetPasswordAsync(currentEmail, pass);
        await DisplayAlert("Succes", "Parola a fost resetata!", "OK");
        await Shell.Current.GoToAsync("///LoginPage");
    }



}