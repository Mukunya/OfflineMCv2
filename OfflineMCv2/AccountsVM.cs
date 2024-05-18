using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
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
        
        public AccountsVM()
        {
            ToggleOfflineDialog = new RelayCommand(() =>
            {
                OfflineAccountDialogOpen = !OfflineAccountDialogOpen;
                OfflineAccountName = "";
            });
            AddOfflineAccount = new RelayCommand(() =>
            {
                if (OfflineAccountName == "" || OfflineAccountName.Contains(' ')) return;
                Accounts.Add(new MSession(OfflineAccountName,"offline_token", new Guid().ToString()) {UserType = "Offline"});
                OfflineAccountDialogOpen = false;
                OfflineAccountName = "";
                File.WriteAllText("accounts.json",JsonConvert.SerializeObject(Accounts.ToArray()));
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
