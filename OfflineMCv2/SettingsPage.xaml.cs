namespace OfflineMCv2;

public sealed partial class SettingsPage : Page
{
    public SettingsPage()
    {
        DataContext = new SettingsPageVM();
        SetWindowSize();
        this.InitializeComponent();
    }
    private void SetWindowSize()
    {
        var appView = Windows.UI.ViewManagement.ApplicationView.GetForCurrentView();
        appView.TryResizeView(new Windows.Foundation.Size(350, 400));
    }
}
