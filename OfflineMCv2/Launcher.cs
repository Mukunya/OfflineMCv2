using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.Downloader;
using CmlLib.Core.Version;
using CmlLib.Core.VersionLoader;
using CmlLib.Core.VersionMetadata;
using Newtonsoft.Json;
using Uno;
using Windows.System;
using Windows.UI.Core;
using CmlLib.Utils;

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
        
        private MVersion? selectedVersion;
        
        public MVersion? SelectedVersion
        {
            get => selectedVersion;
            set
            {
                if (selectedVersion?.Id != value?.Id)
                {
                    File.WriteAllText("version.txt", selectedVersion?.Id);
                }
                selectedVersion = value;
            }
        }
        
        public MLaunchOption LaunchOption;
        public MinecraftPath Path;
        public CMLauncher CMLauncher;
        public LocalVersionLoader LocalVersionLoader;
        public MojangVersionLoader MojangVersionLoader;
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
            Path = new MinecraftPath(".minecraft", ".minecraft/assets");
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Path.Runtime = ".minecraft/runtime";
            }
            CMLauncher = new CMLauncher(Path);
            LocalVersionLoader = new LocalVersionLoader(Path);
            MojangVersionLoader = new MojangVersionLoader();
            CMLauncher.VersionLoader = LocalVersionLoader;
            CMLauncher.FileDownloader = null;
            CMLauncher.FileChanged += Downloader_ChangeFile;
            CMLauncher.ProgressChanged += Downloader_ChangeProgress;
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                CMLauncher.GameFileCheckers.JavaFileChecker = null;
            }
            if (File.Exists("version.txt"))
            {
                string v = File.ReadAllText("version.txt");
                try
                {
                    selectedVersion = CMLauncher.GetVersion(v);
                }
                catch
                {
                    File.Delete("version.txt");
                }
            }
            if (File.Exists(SettingsPageVM.SettingsFile))
            {
                using (Stream s = File.OpenRead(SettingsPageVM.SettingsFile))
                {
                     LaunchOption = JsonConvert.DeserializeObject<MLaunchOption>(s.ReadToEnd());
                }
                LaunchOption.DockName = RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "Meinkampf" : null;
            }
            else
            {
                LaunchOption = new MLaunchOption();
                LaunchOption.JavaPath = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "included" : "java";
            }
        }
        void Downloader_ChangeProgress(object? _, ProgressChangedEventArgs e) => ProgressChanged?.Invoke(this, e);
        void Downloader_ChangeFile(DownloadFileChangedEventArgs e) => FileChanged?.Invoke(this, e);

        public event EventHandler<ProgressChangedEventArgs> ProgressChanged;
        public event EventHandler<DownloadFileChangedEventArgs> FileChanged;
        public async Task InstallVanillaVersion(MVersionMetadata metadata, bool skipAssets = false)
        {
            var assetChecker = CMLauncher.GameFileCheckers.AssetFileChecker;
            CMLauncher.FileDownloader = new AsyncParallelDownloader();
            if (skipAssets)
            {
                CMLauncher.GameFileCheckers.AssetFileChecker = null;
            }
            await CMLauncher.CheckAndDownloadAsync(await metadata.GetVersionAsync(Path));
            CMLauncher.GameFileCheckers.AssetFileChecker = assetChecker;
        }
        
        public event EventHandler<string> OutputReceived;
        public event EventHandler Exited;
        public async Task Launch()
        {
            App.RootFrame.Navigate(typeof(ConsolePage));
            if (LaunchOption.JavaPath == "included")
            {
                LaunchOption.JavaPath = SelectedVersion.JavaBinaryPath;
            }
            LaunchOption.Session = SelectedAccount;
            Process p = await CMLauncher.CreateProcessAsync(SelectedVersion, LaunchOption, false);
            ProcessUtil util = new ProcessUtil(p);
            util.OutputReceived += (s, e) =>
            {
                OutputReceived?.Invoke(this,e);
            };
            util.Exited += (s, e) =>
            {
                Exited?.Invoke(this,e);
                App.Dispatcher.RunAsync(CoreDispatcherPriority.High, () =>
                {
                    App.RootFrame.Navigate(typeof(MainPage));
                });
            };
            util.StartWithEvents();
        }
    }
}
