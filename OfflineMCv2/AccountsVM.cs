using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CmlLib.Core.Auth;
using Newtonsoft.Json;

namespace OfflineMCv2
{
    public class AccountsVM: ViewModel
    {
        public ObservableCollection<MSession> Accounts { get; set; } = [];
        
        public AccountsVM()
        {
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
