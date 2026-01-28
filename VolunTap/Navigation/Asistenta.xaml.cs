using VolunTap.Resources.ReusableClasses;
using VolunTap.Services;
using System;
using Microsoft.Maui.Controls.Shapes;

namespace VolunTap.Navigation
{
    public partial class Asistenta : ContentPage
    {
        public Asistenta()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            ChatStack.Children.Clear();
            AddBotMessage($"Bine ai venit, {UserSessionProfile.FirstName}! Cu ce te pot ajuta?");
        }

        protected override bool OnBackButtonPressed()
        {
            return true;
        }

        private void OnSendClicked(object sender, EventArgs e)
        {
            string? userMsg = MessageEntry.Text?.Trim();
            if (string.IsNullOrEmpty(userMsg))
                return;

            ImageSource imageSource = UserSessionProfile.ProfileImage.Length > 0
                ? ImageSource.FromStream(() => new MemoryStream(UserSessionProfile.ProfileImage))
                : "defaultuser.svg";


            AddUserMessage($"{UserSessionProfile.FirstName} {UserSessionProfile.LastName}", userMsg, imageSource);
            MessageEntry.Text = string.Empty;

            string botReply = AsistentaHelper.GetReply(userMsg);

            AddBotMessage(botReply);
        }


        // Afisare mesaj utilizator
        void AddUserMessage(string userName, string message, ImageSource imageUrl)
        {
            var layout = new HorizontalStackLayout
            {
                Spacing = 10,
                Padding = new Thickness(0, 4, 0, 4),
                Children =
                {
                    new Image
                    {
                        Source = imageUrl,
                        WidthRequest = 36,
                        HeightRequest = 36,
                        Aspect = Aspect.AspectFill,
                        VerticalOptions = LayoutOptions.Start,
                        Margin = new Thickness(0,0,6,0),
                        Clip = new EllipseGeometry { Center = new Point(18, 18), RadiusX = 18, RadiusY = 18 }

                    },
                    new VerticalStackLayout
                    {
                        Children =
                        {
                            new Label
                            {
                                Text = userName,
                                FontAttributes = FontAttributes.Bold,
                                FontSize = 12
                            },
                            new Border
                            {
                                Padding = new Thickness(8,4,8,4),
                                BackgroundColor = Color.FromArgb("#F2F2F2"),
                                MaximumWidthRequest = 280,
                                Content = new Label
                                {
                                    Text = message,
                                    FontSize = 14,
                                    LineBreakMode = LineBreakMode.WordWrap,
                                    MaximumWidthRequest = 280,
                                    HorizontalOptions = LayoutOptions.Start
                                },
                            }
                        }
                    }
                }
            };
            ChatStack.Children.Add(layout);
            ScrollToEnd();
        }

        // Functie pentru afisare mesaj bot
        void AddBotMessage(string message, string botName = "BOT ASISTENTA VOLUNTAP", string botImage = "bot_icon.png")
        {
            var layout = new HorizontalStackLayout
            {
                Spacing = 10,
                Padding = new Thickness(0, 4, 0, 4),
                Children =
                {
                    new Image
                    {
                        Source = botImage,
                        WidthRequest = 36,
                        HeightRequest = 36,
                        Aspect = Aspect.AspectFill,
                        VerticalOptions = LayoutOptions.Start,
                        Margin = new Thickness(0,0,6,0)
                    },
                    new VerticalStackLayout
                    {
                        Children =
                        {
                            new Label
                            {
                                Text = botName,
                                FontAttributes = FontAttributes.Bold,
                                FontSize = 12,
                                TextColor = Color.FromArgb("#30a785")
                            },
                            new Border
                            {
                                Padding = new Thickness(8,4,8,4),
                                BackgroundColor = Color.FromArgb("#E6F9FD"),
                                MaximumWidthRequest = 280,
                                Content = new Label
                                {
                                    Text = message,
                                    FontSize = 14,
                                    LineBreakMode = LineBreakMode.WordWrap,
                                    MaximumWidthRequest = 280,
                                    HorizontalOptions = LayoutOptions.Start
                                },
                            }
                        }
                    }
                }
            };
            ChatStack.Children.Add(layout);
            ScrollToEnd();
        }

        // Scroll la final dupa ce adaug mesaj
        void ScrollToEnd()
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(50);
                await ChatScroll.ScrollToAsync(0, ChatStack.Height, false);
            });
        }
    }
}
