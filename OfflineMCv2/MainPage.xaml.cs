namespace OfflineMCv2;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }
    
    private void Accounts_OnClick(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AccountsPage));
    }
    private void Settings_OnClick(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(SettingsPage));
    }
}
