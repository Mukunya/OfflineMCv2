using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Core;
using CmlLib.Core.Auth;
using Newtonsoft.Json;

namespace OfflineMCv2
{
    public class AccountsVM: ViewModel
    {
        public ObservableCollection<MSession> Accounts { get; set; } = [];
        private bool _OfflineAccountDialogOpen = false;
        
        public bool OfflineAccountDialogOpen
        {
            get => _OfflineAccountDialogOpen;
            set
            {
                _OfflineAccountDialogOpen = value;
                OnPropertyChanged();
            }
        }
        private string _OfflineAccountName = string.Empty;
        
        public string OfflineAccountName
        {
            get { return _OfflineAccountName; }
            set
            {
                _OfflineAccountName = value;
                OnPropertyChanged();
            }
        }
        public ICommand ToggleOfflineDialog { get; }
        public ICommand AddOfflineAccount { get; }
        public ICommand DeleteAccount { get; }
        public ICommand ChooseAccount { get; }
        
        public AccountsVM()
        {
            ToggleOfflineDialog = new RelayCommand(_ =>
            {
                OfflineAccountDialogOpen = !OfflineAccountDialogOpen;
                OfflineAccountName = "";
            });
            AddOfflineAccount = new RelayCommand(_ =>
            {
                if (OfflineAccountName == "" || OfflineAccountName.Contains(' ')) return;
                Accounts.Add(new MSession(OfflineAccountName,"offline_token", Guid.NewGuid().ToString()) {UserType = "Offline"});
                OfflineAccountDialogOpen = false;
                OfflineAccountName = "";
                File.WriteAllText("accounts.json",JsonConvert.SerializeObject(Accounts.ToArray()));
            });
            DeleteAccount = new RelayCommand(p =>
            {

                MSession? a = p as MSession;
                if (App.Launcher.SelectedAccount.UUID == a.UUID)
                {
                    App.Launcher.SelectedAccount = null;
                }
                if (a != null)
                {
                    Accounts.Remove(a);
                    File.WriteAllText("accounts.json", JsonConvert.SerializeObject(Accounts.ToArray()));
                }

            });
            ChooseAccount = new RelayCommand(p =>
            {
                App.Launcher.SelectedAccount = p as MSession;
                App.Dispatcher.RunAsync(CoreDispatcherPriority.High,()=>{
                    App.RootFrame.Navigate(typeof(MainPage));
                });
               
            });
            if (File.Exists("accounts.json"))
            {
                using (Stream s = File.OpenRead("accounts.json"))
                {
                    MSession[] sessions = JsonConvert.DeserializeObject<MSession[]>(s.ReadToEnd());
                    Accounts.Clear();
                    foreach (var session in sessions)
                    {
                        Accounts.Add(session);
                    }
                }
            }
        }


    }
}
