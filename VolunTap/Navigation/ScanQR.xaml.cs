using System.Linq;
using Microsoft.Maui.Controls;
using ZXing.Net.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Controls.Compatibility;
using ZXing.Net.Maui;

namespace VolunTap.Navigation;

public partial class ScanQR : ContentPage
{
    // Retinem referinta la camera
    private CameraBarcodeReaderView barcodeReaderView;

    public ScanQR()
    {
        InitializeComponent();
    }

    [Obsolete]
    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Daca camera exista deja o scoatem
        if (barcodeReaderView != null)
        {
            if (barcodeReaderView.Parent is Layout<View> parent)
                parent.Children.Remove(barcodeReaderView);
            barcodeReaderView = null;
        }

        // Creeaza o noua instanta a camerei
        barcodeReaderView = new CameraBarcodeReaderView
        {
            IsDetecting = true,
            VerticalOptions = LayoutOptions.FillAndExpand,
            HorizontalOptions = LayoutOptions.FillAndExpand
        };

        // Seteaza evenimentul cand se detecteaza coduri
        barcodeReaderView.BarcodesDetected += OnBarcodeDetected;

        // Adaugam camera in container
        cameraContainer.Children.Add(barcodeReaderView);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Opresc scanarea si eliminam event handler-ul ca sa evitam leak-uri
        if (barcodeReaderView != null)
        {
            barcodeReaderView.IsDetecting = false;
            barcodeReaderView.BarcodesDetected -= OnBarcodeDetected;
        }
    }

    private async void OnBarcodeDetected(object sender, BarcodeDetectionEventArgs e)
    {
        var barcode = e.Results.FirstOrDefault();
        if (barcode != null)
        {
            // Opreste scanarea pentru a nu procesa in continuu
            barcodeReaderView.IsDetecting = false;

            // Navigheaza catre EventDetailsPage cu eventId scanat
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await Shell.Current.GoToAsync($"//EventDetailsPage?eventId={barcode.Value}");
            });
        }
    }
}
