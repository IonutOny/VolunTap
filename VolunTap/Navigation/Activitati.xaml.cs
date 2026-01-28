using System.Diagnostics;
using VolunTap.Resources.ReusableClasses;
using VolunTap.Services;

namespace VolunTap.Navigation;

public partial class Activitati : ContentPage
{
    private FirebaseService _firebaseService;
    private List<EventPreviewModel> allEvents = new();

    public Activitati()
    {
        InitializeComponent();
        _firebaseService = new FirebaseService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var tabs = new List<string>
    {
        "Evenimente In Desfasurare",
        "Evenimente Incheiate"
    };

        if (UserSession.Role == "organizer")
        {
            tabs.Add("Evenimentele Mele In Desfasurare");
            tabs.Add("Evenimentele Mele Incheiate");
        }

        tabs.Add("Evenimente In Desfasurare La Care Particip");
        tabs.Add("Evenimente Incheiate La Care Am Participat");

        TabPicker.ItemsSource = tabs;
        TabPicker.SelectedItem = "Evenimente In Desfasurare"; // Setam Evenimentele Active

        loadingIndicator.IsVisible = true;
        loadingIndicator.IsRunning = true;

        await _firebaseService.LoadParticipationData(UserSession.UserID ?? 0);
        await LoadEvents();

        TabPicker.IsVisible = true;
        loadingIndicator.IsRunning = false;
        loadingIndicator.IsVisible = false;
        loadingText.IsVisible = false;
        Titlu.IsVisible = true;

        AfiseazaButonCreareEveniment();
    }


    protected override bool OnBackButtonPressed()
    { 
        return true;
    }

    private async void OnEventTapped(object sender, ItemTappedEventArgs e)
    {
        // Daca s-a selectat un eveniment
        if (e.Item != null)
        {
            var selected = e.Item as DisplayEvent;
            if (selected?.Original != null)
            {
                await Shell.Current.GoToAsync($"//EventDetailsPage?eventId={selected.Original.EventId}");
            }

    ((ListView)sender).SelectedItem = null;
        }
    }


    private void AfiseazaButonCreareEveniment()
    {
        if (UserSession.Role == "organizer")
        {
            CreeazaEvenimentButton.IsVisible = true;
        }
        else
        {
            CreeazaEvenimentButton.IsVisible = false;
        }
    }

    // Incarcam evenimentele din firebase o singura data
    private async Task LoadEvents()
    {
        allEvents.Clear();
        var firebaseService = new FirebaseService();
        allEvents = await firebaseService.GetEventsPreview();

        // Filtrarea evenimentelor pe baza tabului selectat
        LoadFilteredEvents("Evenimente In Desfasurare");  // Afisam evenimentele active
 
    }

    // Filtrarea evenimentelor pe baza tabului selectat
    private void LoadFilteredEvents(string tab)
    {
        string myUserId = (UserSession.UserID ?? -1).ToString();
        List<EventPreviewModel> filteredEvents = tab switch
        {
            "Evenimente In Desfasurare" => allEvents
                .Where(e => e.Status == "Active")
                .ToList(),

            "Evenimente Incheiate" => allEvents
                .Where(e => e.Status == "Inactive")
                .ToList(),

            "Evenimentele Mele In Desfasurare" => allEvents
                .Where(e => e.CreatorUsername == UserSession.Username && e.Status == "Active")
                .ToList(),

            "Evenimentele Mele Incheiate" => allEvents
                .Where(e => e.CreatorUsername == UserSession.Username && e.Status == "Inactive")
                .ToList(),

            "Evenimente In Desfasurare La Care Particip" => allEvents
                .Where(e =>
                    FirebaseService.ParticipationCache.TryGetValue(e.EventId, out var users) &&
                    users.Contains(myUserId) &&
                    e.Status == "Active"
                ).ToList(),

            "Evenimente Incheiate La Care Am Participat" => allEvents
                .Where(e =>
                    FirebaseService.ParticipationCache.TryGetValue(e.EventId, out var users) &&
                    users.Contains(myUserId) &&
                    e.Status == "Inactive"
                ).ToList(),

            _ => allEvents
        };

        var displayList = filteredEvents.Select(e => new DisplayEvent
        {
            Title = e.Title,
            Location = e.Location,
            FormattedDateTime = $"{e.Date:dd/MM/yyyy} • {e.Time:hh\\:mm}",
            Original = e
        }).ToList();
        ActiveEventsCollection.ItemsSource = displayList;
        ActiveEventsCollection.IsVisible = true;
    }

    private async void OnCreeazaEvenimentClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//CreareEvenimentPage");
    }


    // Schimbarea tabului
    private async void OnTabChanged(object sender, EventArgs e)
    {
        var selectedTab = TabPicker.SelectedItem?.ToString() ?? "";

        if (selectedTab == "Evenimentele la care particip")
        {
            await _firebaseService.LoadParticipationData(UserSession.UserID ?? 0);
        }

        LoadFilteredEvents(selectedTab);
    }


}

public class DisplayEvent
{
    public required string Title { get; set; }
    public required string Location { get; set; }
    public required string FormattedDateTime { get; set; }
    public required EventPreviewModel Original { get; set; }
}
