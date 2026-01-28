namespace VolunTap.Navigation;
using Microsoft.Maui.Controls;
using VolunTap.Resources.ReusableClasses;
using System.Text.RegularExpressions;

[QueryProperty(nameof(Email), "email")]
public partial class ConfirmRegister : ContentPage
{
    private string email = string.Empty;

    public string Email
    {
        get => email;
        set
        {
            email = value;
            // Actualizam UI-ul cand proprietatea este setata
            if (!string.IsNullOrEmpty(email))
            {
                LabelEmail.Text = email;
            }
        }
    }

    public ConfirmRegister()
    {
        InitializeComponent();
        NavigationPage.SetHasNavigationBar(this, false);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        VerificationCodeEntry.Text = string.Empty;
        LabelEmail.Text = Email;
    }

    protected override bool OnBackButtonPressed()
    {
        // Afisam un popup de confirmare
        Dispatcher.Dispatch(async () =>
        {
            bool result = await DisplayAlert(
                "Confirmare",
                "Vrei să ieși din pagina de verificare a contului?",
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

        if (string.IsNullOrEmpty(VerificationCodeEntry.Text))
        {
            VerificationCodeEntry.FontSize = 18;
        }
        else
        {
            VerificationCodeEntry.FontSize = 24;
        }

    }

    private async void OnVerifyClicked(object sender, EventArgs e)
    {
        string? code = VerificationCodeEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(code))
        {
            await DisplayAlert("Eroare", "Introdu codul de verificare.", "OK");
            return;
        }

        var otpService = new OtpService();

        try
        {
            bool isValid = await otpService.IsOtpValid(Email, code);
            if (isValid)
            {
                await otpService.ActivateUser(Email);
                await otpService.DeleteOtp(Email);

                await DisplayAlert("Succes", "Contul a fost activat!", "OK");
                await Shell.Current.GoToAsync("///LoginPage");
            }
            else
            {
                await DisplayAlert("Eroare", "Cod invalid sau expirat.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
    }


    private async void OnResendCodeClicked(object sender, EventArgs e)
    {
        try
        {
            var otpService = new OtpService();
            await otpService.ResendVerificationCode(Email);

            await DisplayAlert("Succes", "Un nou cod a fost trimis pe email.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"A apărut o eroare: {ex.Message}", "OK");
        }
    }

}