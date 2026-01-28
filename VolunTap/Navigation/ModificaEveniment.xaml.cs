using VolunTap.Resources.Core;
using VolunTap.Resources.ReusableClasses;
using VolunTap.Services;

namespace VolunTap.Navigation;

[QueryProperty(nameof(EventId), "eventId")]
public partial class ModificaEveniment : ContentPage
{
    private string currentEventId = "";
    private FirebaseService firebaseService;
    private string currentCreatorUsername = "";
    private byte[] _eventImageBytes = Array.Empty<byte>();

    public string EventId
    {
        get => currentEventId;
        set
        {
            currentEventId = value;
            LoadEventData();
        }
    }
    public ModificaEveniment()
    {
        InitializeComponent();
        firebaseService = new FirebaseService();
    }

    protected override bool OnBackButtonPressed()
    {
        // Afisam un popup de confirmare
        Dispatcher.Dispatch(async () =>
        {
            bool result = await DisplayAlert(
                "Confirmare",
                "Vrei sa iesi din aceasta pagina?",
                "Da",
                "Nu"
            );

            if (result)
            {
                // Navigam inapoi (ne intoarcem la pagina anterioara)
                await Shell.Current.GoToAsync($"///EventDetailsPage?eventId={EventId}");
            }
        });

        // Previne comportamentul implicit de back
        return true;
    }


    private async void LoadEventData()
    {
        var eventData = await firebaseService.GetEventById(currentEventId);

        if (eventData != null)
        {
            // Seteaza valorile in campurile UI
            TitluEntry.Text = eventData.Title;
            EditorDescriere.Text = eventData.Description;
            LocatieEntry.Text = eventData.Location;
            DatePickerData.Date = eventData.Date;
            OraTimePicker.Time = eventData.Time;
            currentCreatorUsername = eventData.CreatorUsername;
            MemberLimitPicker.SelectedItem = eventData.MemberLimit == 0 ? "Nelimitat" : "Limitat";
            if(eventData.MemberLimit != 0)
            {
                MaxMembersEntry.Text = eventData.MemberLimit.ToString();
            }

            // Incarca imaginea
            if (eventData.EventImage != null && eventData.EventImage.Length > 0)
            {
                EventImage.Source = ImageSource.FromStream(() => new MemoryStream(eventData.EventImage));
                _eventImageBytes = eventData.EventImage; // Pastreaza pentru salvare ulterioara
            }
        }
        else
        {
            await DisplayAlert("Eroare", "Evenimentul nu a fost gasit.", "OK");
            await Shell.Current.GoToAsync(".."); // Navigheaza inapoi
        }
    }

    private void OnMemberLimitChanged(object sender, EventArgs e)
    {
        if (MemberLimitPicker.SelectedIndex == 1) // Limitat
        {
            MaxMembersEntry.IsVisible = true;
            MaxMembersBorder.IsVisible = true;
        }
        else // Nelimitat
        {
            MaxMembersEntry.IsVisible = false;
            MaxMembersBorder.IsVisible = false;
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

            EventImage.Source = ImageSource.FromStream(() => new MemoryStream(_eventImageBytes));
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

    private async void OnSalveazaModificariClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitluEntry.Text) ||
            string.IsNullOrWhiteSpace(EditorDescriere.Text) ||
            string.IsNullOrWhiteSpace(LocatieEntry.Text))
        {
            await DisplayAlert("Eroare", "Completeaza toate campurile.", "OK");
            return;
        }
        int memberLimitValue = 0;
        if (MemberLimitPicker.SelectedItem.ToString() == "Limitat" && !string.IsNullOrEmpty(MaxMembersEntry.Text))
        {
            if (!int.TryParse(MaxMembersEntry.Text, out memberLimitValue))
            {
                await DisplayAlert("Eroare", "Numărul de membri nu este valid.", "OK");
                return;
            }
        }
        if (_eventImageBytes == null || _eventImageBytes.Length == 0)
        {
            await DisplayAlert("Eroare", "Te rog selectează o imagine pentru eveniment.", "OK");
            return;
        }
        var updatedEvent = new EventModel
        {
            EventId = currentEventId,
            Title = TitluEntry.Text,
            Description = EditorDescriere.Text,
            Location = LocatieEntry.Text,
            Date = DatePickerData.Date,
            Time = OraTimePicker.Time,
            MemberLimit = memberLimitValue,
            EventImage = _eventImageBytes,
            Status = "Active",
            CreatorUsername = currentCreatorUsername
        };

        // Verificare membri deja inscrisi
        int currentParticipantCount = await firebaseService.GetParticipantCountAsync(currentEventId);

        // Daca e pe Limitat si pui mai putin decat cati sunt deja inscrisi
        if (MemberLimitPicker.SelectedItem.ToString() == "Limitat" &&
            memberLimitValue < currentParticipantCount)
        {
            await DisplayAlert("Eroare",
                $"Sunt deja {currentParticipantCount} membri inscrisi. Nu poti seta limita la {memberLimitValue}.",
                "OK");
            return;
        }

        // Update in Firebase
        await firebaseService.UpdateEventAsync(updatedEvent);

        // Apel blockchain pentru modificare
        try
        {
            // Creeaza un obiect BlockchainService
            var blockchainService = new BlockchainService(
                BlockchainConfig.rpcUrl,
                BlockchainConfig.contractAddress,
                BlockchainConfig.accountAddress
                );

            await blockchainService.ModifyEventOnBlockchainAsync(
                updatedEvent.EventId,
                updatedEvent.Title,
                updatedEvent.Description,
                updatedEvent.Location,
                (uint)((DateTimeOffset)updatedEvent.Date).ToUnixTimeSeconds(),
                (uint)(updatedEvent.Time.Hours * 3600 + updatedEvent.Time.Minutes * 60),
                updatedEvent.MemberLimit,
                UserSession.Username ?? "necunoscut"
            );
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare Blockchain", ex.Message, "OK");
        }



        await DisplayAlert("Succes", "Evenimentul a fost actualizat.", "OK");

        // Intoarcere la EventDetailsPage
        await Shell.Current.GoToAsync($"///EventDetailsPage?eventId={updatedEvent.EventId}");
    }



}