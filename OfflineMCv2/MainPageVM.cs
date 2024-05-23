using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;
using Windows.Media.Protection.PlayReady;
using Windows.UI.Popups;
using CmlLib.Core.Auth;
using CmlLib.Core.Files;
using CmlLib.Core.Version;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Windows.UI.Core;

namespace OfflineMCv2
{
    public class MainPageVM:ViewModel
    {
        private string _overrideVersion;
        private string? _imageUrl;
        private bool _showImage;
        public ObservableCollection<MSession> Accounts { get; set; } = [];
        public bool ShowImage
        {
            get => _showImage;
            set
            {
                _showImage = value;
                OnPropertyChanged();
            }
        }
        
        public string? ImageUrl
        {
            get => _imageUrl;
            set
            {
                _imageUrl = value;
                OnPropertyChanged();
            }
        }
        
        public MSession SelectedAccount => App.Launcher.SelectedAccount ?? new MSession()
        {
            Username = "No accounts",
            UserType = ""
        };
        
        public MVersion? SelectedVersion
        {
            get => Versions.FirstOrDefault(o=> o.Id == _overrideVersion) ?? App.Launcher.SelectedVersion;
            set
            {
                App.Launcher.SelectedVersion = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LaunchingEnabled));
            }
        }
        
        public bool LaunchingEnabled
        {
            get => App.Launcher.SelectedAccount != null && SelectedVersion != null;
        }
        public ObservableCollection<MVersion> Versions { get; set; } = [];

        public ICommand PlayCommand { get; }
        
        public MainPageVM()
        {
            if (File.Exists("settings.json"))
            {
                JObject settings = JObject.Parse(File.ReadAllText("settings.json"));
                _overrideVersion = settings["overrideVersion"]?.ToString();
            }
            foreach (var metadata in App.Launcher.LocalVersionLoader.GetVersionMetadatas())
            {
                var version = metadata.GetVersion();
                Versions.Add(version);
               /* if (version.Id == SelectedVersion?.Id)
                {
                    SelectedVersion = version;
                }*/
            }
            
            if (App.Launcher.SelectedAccount?.UserType == "Microsoft")
            {
                ShowImage = true;
                ImageUrl = "https://mc-heads.net/avatar/"+ App.Launcher.SelectedAccount.UUID.Replace("-","") + "/32/nohelm.png";
            }
            else
            {
                ShowImage = true;
                ImageUrl = "ms-appx:///OfflineMCv2/Assets/default.png";
            }
            

            PlayCommand = new RelayCommand(async _ =>
            {
                if (SelectedAccount.UserType == "Microsoft")
                {
                    HttpClient client = new HttpClient();
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", SelectedAccount.AccessToken);
                    var response = client.GetAsync("https://api.minecraftservices.com/minecraft/profile").Result;
                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    
                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        MessageDialog dialog = new MessageDialog("Please log again!", "Authentication Error");
                        dialog.ShowAsync();
                        var uuid = SelectedAccount.UUID;
                        App.Launcher.SelectedAccount = null;
                        OnPropertyChanged(nameof(SelectedAccount));
                        Accounts.Clear();
                        foreach (var item in JsonConvert.DeserializeObject<MSession[]>(
                                     File.ReadAllText("accounts.json")))
                        {
                            Accounts.Add(item);
                        }
                        
                        Accounts.Remove(Accounts.First(o => o.UUID == uuid));
                        File.WriteAllText("accounts.json", JsonConvert.SerializeObject(Accounts.ToArray()));
                        App.Dispatcher.RunAsync(CoreDispatcherPriority.High,
                            () => { App.Navigate(typeof(AccountsPage)); });
                    } else App.Launcher.Launch();
                } else App.Launcher.Launch();
            });
        }

    }
}
