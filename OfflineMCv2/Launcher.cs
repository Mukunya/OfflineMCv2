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
using Windows.UI.Popups;
using CmlLib.Core.Installer;
using CmlLib.Utils;
using Windows.Foundation;
using Windows.UI.Notifications;
using CmlLib.Core.Installer.FabricMC;
using Newtonsoft.Json.Linq;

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
        public FabricVersionLoader FabricVersionLoader;
        public const string SettingsFile = "settings.json";
        private JObject LaunchOptions;
        public Launcher()
        {
            if (!File.Exists(SettingsFile))
            {
                LaunchOptions = JObject.FromObject(App.Launcher.LaunchOption);
                LaunchOptions.Add("overrideVersion", null);
                File.WriteAllText(SettingsFile, LaunchOptions.ToString());
            }
            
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
            FabricVersionLoader = new FabricVersionLoader();
            CMLauncher.VersionLoader = LocalVersionLoader;
            CMLauncher.FileDownloader = null;
            CMLauncher.FileChanged += Downloader_ChangeFile;
            CMLauncher.ProgressChanged += Downloader_ChangeProgress;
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
                LaunchOption.JavaPath = "included";
                LaunchOption.VersionType = "OfflineMC";
                LaunchOption.GameLauncherName = "OfflineMC";
            }
        }
        public void Downloader_ChangeProgress(object? _, ProgressChangedEventArgs e) => ProgressChanged?.Invoke(this, e);
        public void Downloader_ChangeFile(DownloadFileChangedEventArgs e) => FileChanged?.Invoke(this, e);

        public event EventHandler<ProgressChangedEventArgs> ProgressChanged;
        public event EventHandler<DownloadFileChangedEventArgs> FileChanged;
        public async Task InstallVersion(MVersionMetadata metadata, bool skipAssets = false)
        {
            var assetChecker = CMLauncher.GameFileCheckers.AssetFileChecker;
            var javaChecker = CMLauncher.GameFileCheckers.JavaFileChecker;
            CMLauncher.FileDownloader = new AsyncParallelDownloader();
            CMLauncher.VersionLoader = new DefaultVersionLoader(Path);
            if (skipAssets)
            {
                CMLauncher.GameFileCheckers.AssetFileChecker = null;
            }
            if (LaunchOption.JavaPath != "included")
            {
                CMLauncher.GameFileCheckers.JavaFileChecker = null;
            }
            IAsyncOperation<ContentDialogResult> operation = new DownloadDialog().ShowAsync();
            await metadata.SaveAsync(Path);
            CMLauncher.VersionLoader = new DefaultVersionLoader(Path);
            _ = await CMLauncher.GetAllVersionsAsync();
            await Launch(true, metadata.GetVersion());
            try
            {
                operation.Cancel();
            }
            catch { }
            CMLauncher.GameFileCheckers.AssetFileChecker = assetChecker;
            CMLauncher.GameFileCheckers.JavaFileChecker = javaChecker;
            CMLauncher.VersionLoader = LocalVersionLoader;
        }

        public event EventHandler<string> OutputReceived;
        public event EventHandler Exited;
        public async Task Launch(bool downloadonly = false, MVersion? SelectedVersion = null)
        {
            if (SelectedVersion == null)
            {
                SelectedVersion = this.SelectedVersion;
            }
            bool includedjre = false;
            if ((!downloadonly) && LaunchOption.JavaPath == "included")
            {
                includedjre = true;
                LaunchOption.JavaPath = SelectedVersion.JavaBinaryPath;
                if (SelectedVersion.JavaBinaryPath != null && !File.Exists(SelectedVersion.JavaBinaryPath))
                {
                    MessageDialog dialog = new MessageDialog("Set included JRE to false in settings, or download the JRE automatically.", "No JRE was installed for this version");
                    dialog.Commands.Add(new UICommand("Close",null,false));
                    dialog.Commands.Add(new UICommand("Download",null,true));
                    dialog.DefaultCommandIndex = 1;
                    dialog.CancelCommandIndex = 0;
                    var result = await dialog.ShowAsync();
                    if ((bool)result.Id)
                    {
                        var assetChecker = CMLauncher.GameFileCheckers.AssetFileChecker;
                        var clientChecker = CMLauncher.GameFileCheckers.ClientFileChecker;
                        var libraryChecker = CMLauncher.GameFileCheckers.LibraryFileChecker;
                        CMLauncher.GameFileCheckers.AssetFileChecker = null;
                        CMLauncher.GameFileCheckers.ClientFileChecker = null;
                        CMLauncher.GameFileCheckers.LibraryFileChecker = null;
                        CMLauncher.FileDownloader = new AsyncParallelDownloader();
                        IAsyncOperation<ContentDialogResult> operation = new DownloadDialog().ShowAsync();
                        await CMLauncher.CheckAndDownloadAsync(SelectedVersion);
                        try
                        {
                            operation.Cancel();
                        }
                        catch{}
                        CMLauncher.GameFileCheckers.AssetFileChecker = assetChecker;
                        CMLauncher.GameFileCheckers.ClientFileChecker = clientChecker;
                        CMLauncher.GameFileCheckers.LibraryFileChecker = libraryChecker;
                    }
                    else
                    {
                        LaunchOption.JavaPath = "included";
                        return;
                    }
                }
            }
            
            LaunchOption.Session = SelectedAccount;
            Process p = await CMLauncher.CreateProcessAsync(CMLauncher.GetVersion(SelectedVersion.Id), LaunchOption, downloadonly);
            if (!downloadonly)
            {
                App.Navigate(typeof(ConsolePage));
                ProcessUtil util = new ProcessUtil(p);
                util.OutputReceived += (s, e) =>
                {
                    OutputReceived?.Invoke(this, e);
                };
                util.Exited += (s, e) =>
                {
                    Exited?.Invoke(this, e);
                    App.Dispatcher.RunAsync(CoreDispatcherPriority.High, () =>
                    {
                        App.Navigate(typeof(MainPage));
                    });
                };
                util.StartWithEvents();
            }
            if (includedjre)
            {
                LaunchOption.JavaPath = "included";
            }
        }
    }
}
