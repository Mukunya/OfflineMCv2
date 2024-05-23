using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfflineMCv2;
public partial class AccountsPage : Page
{
    public AccountsPage()
    {
        DataContext = new AccountsVM();
        SetWindowSize();
        InitializeComponent();
    }
    private void Back_OnClick(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(MainPage));
    }
    private void SetWindowSize()
    {
        var appView = Windows.UI.ViewManagement.ApplicationView.GetForCurrentView();
        appView.TryResizeView(new Windows.Foundation.Size(300, 300));
    }
}
