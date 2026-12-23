using System;
using System.IO;
using Windows.Storage;
using Windows.UI.Xaml.Controls;

namespace LonaRPG
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();

            // If the game files were uploaded to the console via Device Portal
            // (File explorer -> LocalState -> www), use them. Otherwise fall back
            // to the copy packaged inside the app.
            string localIndex = Path.Combine(ApplicationData.Current.LocalFolder.Path, "www", "index.html");
            if (File.Exists(localIndex))
                GameView.Navigate(new Uri("ms-appdata:///local/www/index.html"));
            else
                GameView.Navigate(new Uri("ms-appx-web:///www/index.html"));
        }
    }
}
