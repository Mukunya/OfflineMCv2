using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using CmlLib.Core.Auth;
using Newtonsoft.Json;

namespace OfflineMCv2
{
    public class Launcher
    {
        private MSession? selectedAccount;
        
        public MSession? SelectedAccount
        {
            get => selectedAccount;
            set
            {
                selectedAccount = value;
                File.WriteAllText("account.json", JsonConvert.SerializeObject(value));
            }
        }
        
        public Launcher()
        {
            if (File.Exists("account.json"))
            {
                using (Stream s = File.OpenRead("account.json"))
                {
                    selectedAccount = JsonConvert.DeserializeObject<MSession>(s.ReadToEnd());
                }
            }
        }
    }
}
