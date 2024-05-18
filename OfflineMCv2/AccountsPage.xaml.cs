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
        InitializeComponent();
    }
    private void Back_OnClick(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(MainPage));
    }
}
