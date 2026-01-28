namespace VolunTap.Navigation;
using System.IO;
using Microsoft.Maui.Controls;
using VolunTap.Resources.ReusableClasses;
using VolunTap.Services;

public partial class ContulMeu : ContentPage
{

    public ContulMeu()
	{
		InitializeComponent();
		LoadProfileData();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        DisplayRoleBasedButtons();

        LoadProfileData();
    }

    protected override bool OnBackButtonPressed()
    {
        return true;
    }


    private void DisplayRoleBasedButtons()
    {
        // Verifica rolul utilizatorului
        if (UserSession.Role == "admin")
        {
            // Afiseaza butonul "Awaiting Users" pentru admin
            AwaitingUsersButton.IsVisible = true;
            AplicaOrganizatorButton.IsVisible = false;
            RenuntaOrganizatorButton.IsVisible = false;
        }
        else if (UserSession.Role == "user")
        {
            // Afiseaza butonul "Aplica pentru Organizator" pentru useri
            AplicaOrganizatorButton.IsVisible = true;
            RenuntaOrganizatorButton.IsVisible = false;
            AwaitingUsersButton.IsVisible = false;
        }
        else if (UserSession.Role == "organizer")
        {
            // Afiseaza butonul "Renunta la Organizator" pentru organizatori
            RenuntaOrganizatorButton.IsVisible = true;
            AplicaOrganizatorButton.IsVisible = false;
            AwaitingUsersButton.IsVisible = false;
        }
    }

    private async void OnAwaitingUsersClicked(object sender, EventArgs e)
    {
        //  utilizatorul este admin?
        if (UserSession.Role == "admin")
        {
            await Shell.Current.GoToAsync("//AdminAwaitingUsersPage");
        }
        else
        {
            await DisplayAlert("Acces Restricționat", "Numai administratorii pot vizualiza cererile de organizator.", "OK");
        }
    }


    private async void OnAplicaOrganizatorClicked(object sender, EventArgs e)
    {
        var firebaseService = new FirebaseService();
        int userId = UserSession.UserID.GetValueOrDefault(); 
        if (userId != 0)  // utilizatorul este valid?
        {
            await firebaseService.ApplyForOrganizer(userId);
        }
        else
        {
            await DisplayAlert("Eroare", "ID-ul utilizatorului nu este valid.", "OK");
        }

        await DisplayAlert("Succes", "Ai aplicat pentru a deveni organizator!", "OK");
        DisplayRoleBasedButtons();  // actualizare butoane
    }

    private async void OnRenuntaOrganizatorClicked(object sender, EventArgs e)
    {
        var firebaseService = new FirebaseService();
        int userId = UserSession.UserID.GetValueOrDefault();
        if (userId != 0)
        {
            await firebaseService.CancelOrganizerStatus(userId);
        }
        else
        {
            await DisplayAlert("Eroare", "ID-ul utilizatorului nu este valid.", "OK");
        }
        await DisplayAlert("Succes", "Ai renunțat la statutul de organizator.", "OK");
        DisplayRoleBasedButtons();  // actualizare butoane
    }


    private void LoadProfileData()
    {
        FirstNameEntry.Text = UserSessionProfile.FirstName;
        LastNameEntry.Text = UserSessionProfile.LastName;

        if (UserSessionProfile.BirthDate != DateTime.MinValue)
        {
            BirthDatePicker.Date = UserSessionProfile.BirthDate;
        }
        else
        {
            BirthDatePicker.Date = DateTime.MinValue; // Valoare default
        }

        GenderPicker.SelectedItem = UserSessionProfile.Gender;
        BioEditor.Text = UserSessionProfile.Bio;

        if (UserSessionProfile.ProfileImage.Length > 0)
        {
            ProfileImage.Source = ImageSource.FromStream(() => new MemoryStream(UserSessionProfile.ProfileImage));
        }
        else
        {
            ProfileImage.Source = "defaultuser.svg"; // Imagine default
        }
    }

    private async void OnSaveProfileClicked(object sender, EventArgs e)
    {
        try
        {
            int? userId = UserSession.UserID;
            if (userId == null || userId == 0)
            {
                await DisplayAlert("Eroare", "Utilizatorul nu este autentificat.", "OK");
                return;
            }

            // Extrage imaginea
            byte[] profileImageBytes = Array.Empty<byte>();
            if (ProfileImage.Source is StreamImageSource streamSource)
            {
                var stream = await streamSource.Stream.Invoke(new CancellationToken());
                using var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);
                profileImageBytes = memoryStream.ToArray();
            }

            var service = new FirebaseService();
            await service.SaveUserProfileToFirebase(
                userId.Value,
                FirstNameEntry.Text ?? string.Empty,
                LastNameEntry.Text ?? string.Empty,
                BirthDatePicker.Date,
                GenderPicker.SelectedItem?.ToString() ?? string.Empty,
                BioEditor.Text ?? string.Empty,
                profileImageBytes
            );

            // Update local session
            UserSessionProfile.FirstName = FirstNameEntry.Text ?? string.Empty;
            UserSessionProfile.LastName = LastNameEntry.Text ?? string.Empty;
            UserSessionProfile.BirthDate = BirthDatePicker.Date;
            UserSessionProfile.Gender = GenderPicker.SelectedItem?.ToString() ?? string.Empty;
            UserSessionProfile.Bio = BioEditor.Text ?? string.Empty;
            UserSessionProfile.ProfileImage = profileImageBytes;

            await DisplayAlert("Succes", "Profilul a fost actualizat cu succes!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"A aparut o eroare la salvarea profilului: {ex.Message}", "OK");
        }
    }


    private async void OnChangeImageClicked(object sender, EventArgs e)
    {
        try
        {
            var imageService = new ImageService();
            var imageBytes = await imageService.PickImageAsync();

            if (imageBytes.Length == 0)
            {
                await DisplayAlert("Info", "Nu ai selectat nicio imagine.", "OK");
                return;
            }

            ProfileImage.Source = ImageSource.FromStream(() => new MemoryStream(imageBytes));
            UserSessionProfile.ProfileImage = imageBytes;
        }
        catch (InvalidDataException ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
        catch (FeatureNotSupportedException)
        {
            await DisplayAlert("Eroare", "Aceasta functionalitate nu este suportata pe acest dispozitiv.", "OK");
        }
        catch (PermissionException)
        {
            await DisplayAlert("Eroare", "Nu ai acordat permisiunea de a accesa galeria.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"A aparut o eroare: {ex.Message}", "OK");
        }
    }


    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirmLogout = await DisplayAlert(
            "Logout",
            "Esti sigur ca vrei sa te deloghezi?",
            "Da",
            "Nu");

        if (confirmLogout)
        {
            var authService = new AuthService();
            authService.Logout();

            await Shell.Current.GoToAsync("///LoginPage");
        }
    }


}