using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CmlLib.Core.Auth;
using CmlLib.Core.Version;

namespace OfflineMCv2
{
    public class MainPageVM:ViewModel
    {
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
            
            PlayCommand = new RelayCommand(_ =>
            {
                App.Launcher.Launch();
            });
        }
    }
}
