using VolunTap.Resources.Core;
using VolunTap.Resources.ReusableClasses;
using VolunTap.Services;

namespace VolunTap.Navigation;

public partial class CreareEveniment : ContentPage
{
    private byte[]? _eventImageBytes;
    private readonly LMStudioService _lmStudioService = new LMStudioService();

    public CreareEveniment()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();
        MemberLimitPicker.SelectedIndex = 0;
        EventTitleEntry.Text = string.Empty;
        EventDescriptionEditor.Text = string.Empty;
        EventLocationEntry.Text = string.Empty;
        EventDatePicker.Date = DateTime.Now.Date;
        EventTimePicker.Time = DateTime.Now.TimeOfDay;
        MaxMembersEntry.Text = string.Empty;
        EventImage.Source = null;
        ImagesLabel.IsVisible = true;
    }
    protected override bool OnBackButtonPressed()
    {
        // Afisam un popup de confirmare
        Dispatcher.Dispatch(async () =>
        {
            bool result = await DisplayAlert(
                "Confirmare",
                "Vrei sa iesi din pagina de creare a evenimentului?",
                "Da",
                "Nu"
            );

            if (result)
            {
                // Navigam inapoi 
                await Shell.Current.GoToAsync("///ActivitatiPage");
            }
        });

        // Previne comportamentul implicit de back
        return true;
    }

    private async void OnEventTitleUnfocused (object sender, FocusEventArgs e)
    {
        string? titluCurent = EventTitleEntry.Text?.Trim();
        if (string.IsNullOrEmpty(titluCurent))
            return;

        bool vreaGenerare = await DisplayAlert("Genereaza titlu AI",
            "Vrei sa generezi un titlu mai complex folosind AI?", "Da", "Nu");

        if (!vreaGenerare)
            return;

        // Dezactiveaza UI cat astepti raspuns
        EventTitleEntry.IsEnabled = false;

        string titluNou = await _lmStudioService.GenereazaTitluComplexAsync(titluCurent);

        if (!string.IsNullOrEmpty(titluNou))
        {
            EventTitleEntry.Text = titluNou;
        }

        EventTitleEntry.IsEnabled = true;
    }


    private async void OnGenerareDescriereClicked(object sender, EventArgs e)
    {
        string? titlu = EventTitleEntry.Text?.Trim();

        if (string.IsNullOrEmpty(titlu))
        {
            await DisplayAlert("Eroare", "Te rog introdu titlul evenimentului mai intai.", "OK");
            return;
        }

    // dezactiveaza butonul cat timp se asteapta raspunsul
    ((Button)sender).IsEnabled = false;
        ((Button)sender).Text = "Se genereaza descrierea...";

        string descriereGenerata = await _lmStudioService.GenereazaDescriereEveniment(titlu);

        EventDescriptionEditor.Text = descriereGenerata;

        // reactiveaza butonul
        ((Button)sender).IsEnabled = true;
        ((Button)sender).Text = "Genereaza Descriere cu AI";
    }

    private async void OnMemberLimitChanged(object sender, EventArgs e)
    {
        if (MemberLimitPicker.SelectedIndex == 1) // Limitat
        {
            MaxMembersEntry.IsVisible = true;
            MaxMembersBorder.IsVisible = true;

            string? titlu = EventTitleEntry.Text?.Trim();
            if (string.IsNullOrEmpty(titlu))
            {
                SugestieMembriLabel.IsVisible = false;
                return;
            }

            SugestieMembriLabel.Text = "Se calculeaza sugestia...";
            SugestieMembriLabel.IsVisible = true;

            string sugestie = await _lmStudioService.GenereazaSugestieMembriAsync(titlu);
            SugestieMembriLabel.Text = $"Sugestie AI: {sugestie}";
        }
        else // Nelimitat
        {
            MaxMembersEntry.IsVisible = false;
            MaxMembersBorder.IsVisible = false;
            SugestieMembriLabel.IsVisible = false;
        }
    }

    private async void OnUploadImageClicked(object sender, EventArgs e)
    {
        try
        {
            // Selecteaza o imagine
            var imageService = new ImageService();
            _eventImageBytes = await imageService.PickImageAsync();

            if (_eventImageBytes.Length == 0)
            {
                await DisplayAlert("Info", "Nu ai selectat nicio imagine.", "OK");
                return;
            }

            // Seteaza imaginea selectata in UI
            EventImage.Source = ImageSource.FromStream(() => new MemoryStream(_eventImageBytes));
            ImagesLabel.IsVisible = false;
        }
        catch (InvalidDataException ex)
        {
            await DisplayAlert("Eroare", ex.Message, "OK");
        }
        catch (FeatureNotSupportedException)
        {
            await DisplayAlert("Eroare", "Această funcționalitate nu este suportată pe acest dispozitiv.", "OK");
        }
        catch (PermissionException)
        {
            await DisplayAlert("Eroare", "Nu ai acordat permisiunea de a accesa galeria.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"A apărut o eroare: {ex.Message}", "OK");
        }
    }

    private async void OnCreateEventClicked(object sender, EventArgs e)
    {
        // Verifica toate campurile si creeaza evenimentul in Firebase
        var eventTitle = EventTitleEntry.Text;
        var eventDescription = EventDescriptionEditor.Text;
        var eventLocation = EventLocationEntry.Text;
        var eventDate = EventDatePicker.Date;
        var eventTime = EventTimePicker.Time;
        int memberLimit = 0;

        // Verifica numarul de membri
        if (MemberLimitPicker.SelectedItem.ToString() == "Limitat" && !string.IsNullOrEmpty(MaxMembersEntry.Text))
        {
            if (!int.TryParse(MaxMembersEntry.Text, out memberLimit))
            {
                await DisplayAlert("Eroare", "Numărul de membri nu este valid.", "OK");
                return;
            }
        }

        // Verifica daca toate campurile sunt completate
        if (string.IsNullOrEmpty(eventTitle) || string.IsNullOrEmpty(eventDescription) || string.IsNullOrEmpty(eventLocation))
        {
            await DisplayAlert("Eroare", "Te rog completează toate câmpurile!", "OK");
            return;
        }

        // Verifica daca imaginea a fost selectata
        if (_eventImageBytes == null || _eventImageBytes.Length == 0)
        {
            await DisplayAlert("Eroare", "Te rog selectează o imagine pentru eveniment.", "OK");
            return;
        }

        string currentUsername = UserSession.Username ?? "";

        // Creeaza un ID aleatoriu intre 1000 si 9999
        Random random = new Random();
        int randomEventId = random.Next(1000, 10000);

        // Creeaza un obiect pentru eveniment in Firebase
        var firebaseService = new FirebaseService();
        bool success = await firebaseService.CreateEvent(
            eventTitle,
            eventDescription,
            eventLocation,
            eventDate,
            eventTime,
            memberLimit,
            _eventImageBytes, // Trimite imaginea ca sir base64 la Firebase
            randomEventId,
            currentUsername 
        );

        // Adauga evenimentul si pe blockchain
        if (success)
        {
            // Converteste la timestamp
            uint eventDateTimestamp = (uint)(eventDate - DateTime.MinValue).TotalSeconds;
            uint eventTimeTimestamp = (uint)eventTime.TotalSeconds;

            if (eventTime.TotalSeconds <= 0)
            {
                await DisplayAlert("Eroare", "Ora evenimentului nu este validă.", "OK");
                return;
            }

            // Creeaza un obiect BlockchainService
            var blockchainService = new BlockchainService(
                BlockchainConfig.rpcUrl,
                BlockchainConfig.contractAddress,
                BlockchainConfig.accountAddress
                );


            // Apeleaza functia pentru a salva evenimentul pe blockchain
            string txHash = await blockchainService.AddEventToBlockchainAsync(
                randomEventId.ToString(),
                eventTitle,
                eventDescription,
                eventLocation,
                eventDateTimestamp, 
                eventTimeTimestamp,  
                memberLimit,
                currentUsername
            );

            await DisplayAlert("Succes", "Evenimentul a fost creat cu succes și pe blockchain! TxHash: " + txHash, "OK");
            await Shell.Current.GoToAsync("//ActivitatiPage"); 
        }
    }







}