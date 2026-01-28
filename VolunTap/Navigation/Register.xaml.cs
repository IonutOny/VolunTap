namespace VolunTap.Navigation;
using Microsoft.Maui.Controls;
using System.Text.RegularExpressions;
using VolunTap.Resources.ReusableClasses;
using VolunTap.Services;

public partial class Register : ContentPage
{
    public Register()
    {
        InitializeComponent();
        NavigationPage.SetHasNavigationBar(this, false);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        UsernameEntry.Text = string.Empty;
        PasswordEntry.Text = string.Empty;
        ConfirmPasswordEntry.Text = string.Empty;
        EmailEntry.Text = string.Empty;

        UsernameRules.IsVisible = false;
        PasswordRules.IsVisible = false;
        ConfirmPasswordRules.IsVisible = false;
        EmailRules.IsVisible = false;

    }
    protected override bool OnBackButtonPressed()
    {
        // Afisam un popup de confirmare
        Dispatcher.Dispatch(async () =>
        {
            bool result = await DisplayAlert(
                "Confirmare",
                "Vrei sa iesi din pagina de inregistrare?",
                "Da",
                "Nu"
            );

            if (result)
            {
                // Navigam inapoi (ne intoarcem la pagina Login)
                await Shell.Current.GoToAsync("///LoginPage");
            }
        });

        return true;
    }

    // Username focus logic
    private async void OnUsernameFocused(object sender, FocusEventArgs e)
    {
        UsernameRules.IsVisible = true;
        await Task.Delay(200);

        // Mergem cu ecran-ul la urmatorul entry
        await MainScrollView.ScrollToAsync(PasswordBorder, ScrollToPosition.MakeVisible, true);
    }

    private void OnUsernameUnfocused(object sender, FocusEventArgs e)
    {
        string username = UsernameEntry.Text ?? "";

        if (string.IsNullOrEmpty(username))
        {
            UsernameRules.IsVisible = false;
            UsernameBorder.Stroke = Colors.Black;
            return;
        }

        // Verificam regula
        if (username.Length >= 5)
        {
            UsernameRules.IsVisible = false;
            UsernameBorder.Stroke = Colors.Black;
        }
        else
        {
            UsernameRules.IsVisible = true;
            UsernameBorder.Stroke = Colors.DarkRed;
        }
    }

    private void OnUsernameTextChanged(object sender, TextChangedEventArgs e)
    {
        string username = e.NewTextValue ?? "";

        if (string.IsNullOrEmpty(username))
        {
            UsernameBorder.Stroke = Colors.Black;
            return;
        }

        // Verificam regula
        bool isValidUsername = username.Length >= 5;


        UsernameRule.TextColor = isValidUsername ? Colors.Black : Colors.Gray;
        UsernameBorder.Stroke = isValidUsername ? Colors.Black : Colors.DarkRed;
        UsernameRules.IsVisible = true;
    }



    // Password focus logic
    private async void OnPasswordFocused(object sender, FocusEventArgs e)
    {
        PasswordRules.IsVisible = true; // Afiseaza regulile
        await Task.Delay(200);

        // Mergem cu ecran-ul la urmatorul entry
        await MainScrollView.ScrollToAsync(ConfirmPasswordBorder, ScrollToPosition.MakeVisible, true);
    }

    private void OnPasswordUnfocused(object sender, FocusEventArgs e)
    {
        string password = PasswordEntry.Text ?? "";

        if (string.IsNullOrEmpty(password))
        {
            PasswordRules.IsVisible = false;
            PasswordBorder.Stroke = Colors.Black;
            return;
        }

        // Verificam toate regulile
        bool allRulesValid = password.Length >= 8 &&
                             Regex.IsMatch(password, @"[A-Z]") &&
                             Regex.IsMatch(password, @"[a-z]") &&
                             Regex.IsMatch(password, @"[\W_]") &&
                             Regex.IsMatch(password, @"\d");

        if (allRulesValid)
        {
            PasswordRules.IsVisible = false;
            PasswordBorder.Stroke = Colors.Black;
        }
        else
        {
            PasswordRules.IsVisible = true;
            PasswordBorder.Stroke = Colors.DarkRed;
        }
    }

    private void OnPasswordTextChanged(object sender, TextChangedEventArgs e)
    {
        string password = e.NewTextValue ?? ""; 

        // Listeaza regulile și verificarile asociate
        var rules = new (Label ruleLabel, Func<string, bool> validation)[]
        {
        (PasswordRule1, pass => pass.Length >= 8),
        (PasswordRule2, pass => Regex.IsMatch(pass, @"[A-Z]")),
        (PasswordRule3, pass => Regex.IsMatch(pass, @"[a-z]")),
        (PasswordRule4, pass => Regex.IsMatch(pass, @"[\W_]")),
        (PasswordRule5, pass => Regex.IsMatch(pass, @"\d"))
        };

        bool allRulesValid = true;

        foreach (var (ruleLabel, validation) in rules)
        {
            if (validation(password))
            {
                ruleLabel.TextColor = Colors.Black;
            }
            else
            {
                ruleLabel.TextColor = Colors.Gray;
                allRulesValid = false;
            }
        }

        if (string.IsNullOrEmpty(password))
        {
            PasswordBorder.Stroke = Colors.Black;
            return;
        }

        PasswordBorder.Stroke = allRulesValid ? Colors.Black : Colors.DarkRed;
        PasswordRules.IsVisible = true;
    }




    // Confirm Password

    private async void OnConfirmPasswordFocused(object sender, FocusEventArgs e)
    {
        ConfirmPasswordRules.IsVisible = true; // Afiseaza regulile

        await Task.Delay(200);

        // Mergem cu ecran-ul la urmatorul entry
        await MainScrollView.ScrollToAsync(EmailBorder, ScrollToPosition.MakeVisible, true);
    }

    private void OnConfirmPasswordUnfocused(object sender, FocusEventArgs e)
    {
        string confirmPassword = ConfirmPasswordEntry.Text ?? "";
        string originalPassword = PasswordEntry.Text ?? "";

        if (string.IsNullOrEmpty(confirmPassword))
        {
            ConfirmPasswordRules.IsVisible = false; 
            ConfirmPasswordBorder.Stroke = Colors.Black; 
            return;
        }

        if (confirmPassword == originalPassword)
        {
            ConfirmPasswordRules.IsVisible = false; 
            ConfirmPasswordBorder.Stroke = Colors.Black; 
        }
        else
        {
            ConfirmPasswordRules.IsVisible = true; 
            ConfirmPasswordBorder.Stroke = Colors.DarkRed; 
        }
    }


    private void OnConfirmPasswordTextChanged(object sender, TextChangedEventArgs e)
    {
        string? password = PasswordEntry.Text?.Trim();
        string? confirmPassword = ConfirmPasswordEntry.Text?.Trim();

        if(string.IsNullOrEmpty(confirmPassword))
        {
            ConfirmPasswordBorder.Stroke = Colors.Black;
            return;
        }

        bool isConfirmPasswordValid = password == confirmPassword;

        ConfirmPasswordRule.TextColor = isConfirmPasswordValid ? Colors.Black : Colors.Gray;

        ConfirmPasswordBorder.Stroke = isConfirmPasswordValid ? Colors.Black : Colors.DarkRed;

        ConfirmPasswordRules.IsVisible = true;

    }

    // Email focus logic
    private async void OnEmailFocused(object sender, FocusEventArgs e)
    {
        EmailRules.IsVisible = true; // Afiseaza regulile
        await Task.Delay(200);

        // Mergem cu ecran-ul la buton
        await MainScrollView.ScrollToAsync(RegisterBtn, ScrollToPosition.MakeVisible, true);
    }

    private void OnEmailUnfocused(object sender, FocusEventArgs e)
    {
        string email = EmailEntry.Text ?? "";

        if (string.IsNullOrEmpty(email))
        {
            EmailRules.IsVisible = false; 
            EmailBorder.Stroke = Colors.Black; 
            return;
        }

        bool isValidEmail = Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        if (isValidEmail)
        {
            EmailRules.IsVisible = false; 
            EmailBorder.Stroke = Colors.Black; 
        }
        else
        {
            EmailRules.IsVisible = true; 
            EmailBorder.Stroke = Colors.DarkRed; 
        }
    }
    private void OnEmailTextChanged(object sender, TextChangedEventArgs e)
    {
        string email = e.NewTextValue ?? "";

        if (string.IsNullOrEmpty(email))
        {
            EmailBorder.Stroke = Colors.Black; 
            return;
        }

        bool isValidEmail = Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        EmailRule.TextColor = isValidEmail ? Colors.Black : Colors.Gray; 
        EmailBorder.Stroke = isValidEmail ? Colors.Black : Colors.DarkRed; 

        EmailRules.IsVisible = true; // Regulile raman vizibile
    }

    // Metoda de validare si inserare in baza de date
    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        string? username = UsernameEntry.Text?.Trim();
        string? password = PasswordEntry.Text?.Trim();
        string? confirmPassword = ConfirmPasswordEntry.Text?.Trim();
        string? email = EmailEntry.Text?.Trim();

        var registerService = new RegisterService();

        if (!registerService.ValidateUsername(username))
        {
            await DisplayAlert("Error", "Username must have at least 5 characters.", "OK");
            return;
        }

        if (!registerService.ValidatePassword(password))
        {
            await DisplayAlert("Error", "Password must meet all the specified conditions.", "OK");
            return;
        }

        if (password != confirmPassword)
        {
            await DisplayAlert("Error", "Passwords do not match.", "OK");
            return;
        }

        if (!registerService.ValidateEmail(email))
        {
            await DisplayAlert("Error", "Invalid email format.", "OK");
            return;
        }

        try
        {
            if (await registerService.IsUsernameOrEmailTaken(username!, email!))
            {
                await DisplayAlert("Error", "Username or email is already in use.", "OK");
                return;
            }

            string code = ActivationCodeGenerator.Generate();
            await registerService.RegisterUser(username!, password!, email!, code);

            var emailSettings = AppConfig.GetEmailSettings();
            var emailService = new EmailService(
                emailSettings.SmtpServer,
                emailSettings.SmtpPort,
                emailSettings.SenderEmail,
                emailSettings.SenderPassword
            );

            await emailService.SendVerificationEmail(email!, code);
            await Shell.Current.GoToAsync($"///ConfirmRegisterPage?email={email}");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
        }
    }


    // Eveniment pentru textul "Conecteaza-te"
    private async void ConnectAccount(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///LoginPage");
    }


}

