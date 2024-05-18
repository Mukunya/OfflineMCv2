using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.VersionLoader;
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
        
        public MinecraftPath Path;
        public CMLauncher CMLauncher;
        public Launcher()
        {
            if (File.Exists("account.json"))
            {
                using (Stream s = File.OpenRead("account.json"))
                {
                    selectedAccount = JsonConvert.DeserializeObject<MSession>(s.ReadToEnd());
                }
            }

            
            if (!Directory.Exists(".minecraft"))
            {
                Directory.CreateDirectory(".minecraft");
            }
            Path = new MinecraftPath(".minecraft", ".minecraft/assets") { Runtime = ".minecraft/runtime" };
            CMLauncher = new CMLauncher(Path);
            CMLauncher.VersionLoader = new LocalVersionLoader(Path);
            CMLauncher.FileDownloader = null;
        }
    }
}
