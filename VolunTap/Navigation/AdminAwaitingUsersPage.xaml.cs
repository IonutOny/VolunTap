using VolunTap.Services;

namespace VolunTap.Navigation;

public partial class AdminAwaitingUsersPage : ContentPage
{
    private FirebaseService _firebaseService;

    public AdminAwaitingUsersPage()
    {
        InitializeComponent();
        _firebaseService = new FirebaseService();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadPendingRequests();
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
                await Shell.Current.GoToAsync("///ContulMeuPage");
            }
        });

        // Previne comportamentul implicit de back
        return true;
    }

    private async void OnItemTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item != null)
        {
            // Preia elementul selectat din ListView
            var selectedRequest = (OrganizerRequest)e.Item;

            await DisplayAlert("Cerere selectata", $"Utilizatorul {selectedRequest.Username} a aplicat pentru rolul de {selectedRequest.Role}", "OK");
        }
    }

    private async void LoadPendingRequests()
    {
        try
        {
            var requests = await _firebaseService.GetOrganizerRequests(); // Functie care preia cererile
            if (requests == null || !requests.Any())
            {
                await DisplayAlert("Info", "Nu sunt cereri in asteptare.", "OK");
            }
            else
            {
                AwaitingUsersListView.ItemsSource = requests;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"A apărut o eroare la încărcarea cererilor: {ex.Message}", "OK");
        }
    }

    private async void OnAcceptClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var request = (OrganizerRequest)button.BindingContext;
        await _firebaseService.UpdateOrganizerRequestStatus(request, true);

        await DisplayAlert("Success", "User accepted as organizer.", "OK");
        LoadPendingRequests(); // Reincarcam Cererile
    }

    private async void OnRejectClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var request = (OrganizerRequest)button.BindingContext;
        await _firebaseService.UpdateOrganizerRequestStatus(request, false);

        await DisplayAlert("Success", "User request rejected.", "OK");
        LoadPendingRequests(); // Reincarcam Cererile
    }

}