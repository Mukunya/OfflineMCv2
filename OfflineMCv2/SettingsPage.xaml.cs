namespace OfflineMCv2;

public sealed partial class SettingsPage : Page
{
    public SettingsPage()
    {
        DataContext = new SettingsPageVM();
        this.InitializeComponent();
    }
}
