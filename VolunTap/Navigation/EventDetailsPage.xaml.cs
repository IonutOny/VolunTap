using Firebase.Database;
using System.ComponentModel;
using VolunTap.Helpers;
using VolunTap.Resources.Core;
using VolunTap.Resources.ReusableClasses;
using VolunTap.Services;

namespace VolunTap.Navigation
{
    [QueryProperty(nameof(EventId), "eventId")]
    public partial class EventDetailsPage : ContentPage
    {
        private string currentEventId = "";
        public string EventId
        {
            get => currentEventId;
            set
            {
                currentEventId = value;
                if (!string.IsNullOrEmpty(currentEventId))
                {
                    LoadEventData();
                }
            }
        }

        public EventDetailsPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            loadingIndicator.IsRunning = true;
            loadingIndicator.IsVisible = true;
            LoadingLabel.IsVisible = true;
            PageContent.IsVisible = false;
            ButonIncheieEveniment.IsVisible = false;
            ButonModificaEveniment.IsVisible = false;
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
                    await Shell.Current.GoToAsync("///ActivitatiPage");
                }
            });

            // Previne comportamentul implicit de back
            return true;
        }
        private async void LoadEventData()
        {
            var firebaseService = new FirebaseService();
            var eventDetails = await firebaseService.GetEventById(currentEventId);
            var participantsCount = await firebaseService.GetParticipantCountAsync(currentEventId);

            if (eventDetails != null)
            {
                EventTitle.Text = eventDetails.Title;
                EventDescription.Text = eventDetails.Description;
                EventLocation.Text = eventDetails.Location;
                byte[] qrBytes = QrCodeHelper.GenerateQrCode(currentEventId);

                var images = new List<ImageSource>
                {
                    ImageSource.FromStream(() => new MemoryStream(eventDetails.EventImage)),
                    ImageSource.FromStream(() => new MemoryStream(qrBytes))
                };

                ImagesCarousel.ItemsSource = images;

                if (eventDetails.MemberLimit > 0)
                {
                    MemberLimitLabel.Text = $"Limita membri: {eventDetails.MemberLimit}";
                }
                else 
                {
                    MemberLimitLabel.Text = "Acest eveniment nu are o limita de membri";
                }
                EventDateLabel.Text = $"Data: {eventDetails.Date.ToShortDateString()}";
                string oraSimpla = eventDetails.Time.ToString().Split('.')[0];
                EventTimeLabel.Text = $"Ora: {oraSimpla}";
                if (eventDetails.Status == "Active" && eventDetails.CreatorUsername != UserSession.Username)
                {
                    bool isParticipating = await firebaseService.IsUserParticipating(currentEventId, UserSession.UserID ?? 0);

                    bool eNelimitat = eventDetails.MemberLimit == 0;
                    bool limitaAtinsa = !eNelimitat && participantsCount >= eventDetails.MemberLimit;

                    if (limitaAtinsa && !isParticipating)
                    {
                        // Limita atinsa si userul NU e inscris
                        ButonParticipa.IsVisible = false;
                        ButonRenunta.IsVisible = false;
                        LabelLimitaAtinsa.IsVisible = true;
                        labelStatusEveniment.IsVisible = false;
                    }
                    else
                    {
                        // Fie nu s-a atins limita, fie e nelimitat, fie e deja inscris
                        ButonParticipa.IsVisible = !isParticipating;
                        ButonRenunta.IsVisible = isParticipating;
                        LabelLimitaAtinsa.IsVisible = false;
                        labelStatusEveniment.IsVisible = false;
                    }
                }

                if (eventDetails.Status == "Active" && eventDetails.CreatorUsername == UserSession.Username)
                {
                    ButonParticipa.IsVisible = false;
                    ButonRenunta.IsVisible = false;
                    ButonIncheieEveniment.IsVisible = true;
                    ButonModificaEveniment.IsVisible = true;
                    labelStatusEveniment.IsVisible = false;
                }

                // Daca evenimentul nu e activ => nu permitem participare
                if (eventDetails.Status != "Active")
                {
                    ButonParticipa.IsVisible = false;
                    ButonRenunta.IsVisible = false;
                    ButonIncheieEveniment.IsVisible = false;
                    ButonModificaEveniment.IsVisible = false;
                    LabelLimitaAtinsa.IsVisible = false;

                    labelStatusEveniment.IsVisible = true;
                    labelStatusEveniment.Text = "Evenimentul s-a Incheiat";
                }

            }
            else
            {
                await DisplayAlert("Eroare", "Evenimentul nu a fost găsit.", "OK");
            }

            // Creeaza un obiect BlockchainService
            var blockchainService = new BlockchainService(
                BlockchainConfig.rpcUrl,
                BlockchainConfig.contractAddress,
                BlockchainConfig.accountAddress
                );

            try
            {
                var history = await blockchainService.GetEventHistoryAsync(currentEventId);
                EventHistoryList.ItemsSource = history;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Blockchain Error] {ex.Message}");
            }

            await Task.Delay(150);

            loadingIndicator.IsRunning = false;
            loadingIndicator.IsVisible = false;
            LoadingLabel.IsVisible = false;
            PageContent.IsVisible = true;
        }

        private async void OnParticipaClicked(object sender, EventArgs e)
        {
            var firebaseService = new FirebaseService();

            try
            {
                // Inscriere in Firebase
                await firebaseService.AddUserToEvent(
                    currentEventId,
                    UserSession.UserID ?? 0,
                    UserSession.Username ?? ""
                );

                // Creeaza un obiect BlockchainService
                var blockchainService = new BlockchainService(
                    BlockchainConfig.rpcUrl,
                    BlockchainConfig.contractAddress,
                    BlockchainConfig.accountAddress
                    );

                // Apeleaza functia care emite eventul UserJoinedEvent pe blockchain
                string txHash = await blockchainService.LogUserJoinAsync(currentEventId, UserSession.Username ?? "necunoscut");

                await DisplayAlert("Succes", $"Te-ai înscris la eveniment!\nTxHash: {txHash}", "OK");

                ButonParticipa.IsVisible = false;
                ButonRenunta.IsVisible = true;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Eroare", $"Nu s-a putut face inscrierea: {ex.Message}", "OK");
            }
        }


        private async void OnRenuntaClicked(object sender, EventArgs e)
        {
            var firebaseService = new FirebaseService();

            await firebaseService.RemoveUserFromEvent(
                currentEventId,
                UserSession.UserID ?? 0
            );

            // Blockchain log
            try
            {
                // Creeaza un obiect BlockchainService
                var blockchainService = new BlockchainService(
                    BlockchainConfig.rpcUrl,
                    BlockchainConfig.contractAddress,
                    BlockchainConfig.accountAddress
                    );
                var txHash = await blockchainService.LogUserLeaveAsync(currentEventId, UserSession.Username ?? "necunoscut");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Eroare Blockchain", ex.Message, "OK");
            }

            await DisplayAlert("Info", "Ai renunțat la eveniment.", "OK");

            ButonRenunta.IsVisible = false;
            ButonParticipa.IsVisible = true;
        }


        private async void OnIncheieEvenimentClicked(object sender, EventArgs e)
        {
            var firebaseService = new FirebaseService();
            await firebaseService.SetEventAsInactive(currentEventId);

            // Creeaza un obiect BlockchainService
            var blockchainService = new BlockchainService(
                BlockchainConfig.rpcUrl,
                BlockchainConfig.contractAddress,
                BlockchainConfig.accountAddress
                );

            try
            {
                var txHash = await blockchainService.UpdateEventStatusOnBlockchainAsync(currentEventId, "Inactiv", UserSession.Username ?? "necunoscut");
                await DisplayAlert("Eveniment încheiat", "Statusul evenimentului a fost actualizat cu succes.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Eroare Blockchain", ex.Message, "OK");
            }
            await Shell.Current.GoToAsync("///ActivitatiPage"); // redirect inapoi

            // O ascundem din UI imediat
            ButonModificaEveniment.IsVisible = false;
            ButonIncheieEveniment.IsVisible = false;
            labelStatusEveniment.IsVisible = true;
            labelStatusEveniment.Text = "Status: Inactiv";
        }

        private async void OnModificaEvenimentClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentEventId))
            {
                await Shell.Current.GoToAsync($"//ModificaEvenimentPage?eventId={currentEventId}");
            }
        }

    }
}
