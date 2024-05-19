using static System.Net.WebRequestMethods;

namespace OfflineMCv2;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
        this.DataContext = new MainPageVM();
    }
    private void Accounts_OnClick(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AccountsPage));
    }
    private void Settings_OnClick(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(SettingsPage));
    }
    
    private void Versions_OnClick(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(VersionsPage));
    }
}
