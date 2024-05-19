using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CmlLib.Core.Auth;
using CmlLib.Core.Files;
using CmlLib.Core.Version;
using Newtonsoft.Json.Linq;

namespace OfflineMCv2
{
    public class MainPageVM:ViewModel
    {

        private string? _imageUrl;
        private bool _showImage;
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
            get => App.Launcher.SelectedVersion;
            set
            {
                App.Launcher.SelectedVersion = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<MVersion> Versions { get; set; } = [];

        public ICommand PlayCommand { get; }
        
        public MainPageVM()
        {
            foreach (var metadata in App.Launcher.LocalVersionLoader.GetVersionMetadatas())
            {
                var version = metadata.GetVersion();
                Versions.Add(version);
                if (version.Id == SelectedVersion?.Id)
                {
                    SelectedVersion = version;
                }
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
            

            PlayCommand = new RelayCommand(_ =>
            {
                App.Launcher.Launch();
            });
        }

    }
}
