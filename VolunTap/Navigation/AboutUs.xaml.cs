using System.Diagnostics;
using System.IO;
using Microsoft.Maui.Controls;
using VolunTap.Resources.ReusableClasses;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;


namespace VolunTap.Navigation;
public partial class AboutUs : ContentPage
{
    public AboutUs()
    {
        InitializeComponent();
        NavigationPage.SetHasBackButton(this, false);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
    }

    protected override bool OnBackButtonPressed()
    {
        return true;
    }

}