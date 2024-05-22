using System.Xml.Linq;
using Newtonsoft.Json.Linq;
using Windows.UI.Core;
using Microsoft.UI.Composition;
using CmlLib.Core.Version;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace OfflineMCv2;
public class SettingsPageVM:ViewModel
{
    public string overrideVersion;
    public ICommand Back { get; }
    public const string SettingsFile = "settings.json";
    private JObject SettingsRead;
    private bool _enableOverrides;
    private JObject LaunchOptions;
    public int MinimumRam
    {
        get => App.Launcher.LaunchOption.MinimumRamMb;
        set
        {
            App.Launcher.LaunchOption.MinimumRamMb = value;
            OnPropertyChanged();
        }
    }
    public int MaximumRam
    {
        get => App.Launcher.LaunchOption.MaximumRamMb;
        set
        {
            App.Launcher.LaunchOption.MaximumRamMb = value;
            OnPropertyChanged();
        }
    }
    public bool Fullscreen
    {
        get => App.Launcher.LaunchOption.FullScreen;
        set
        {
            App.Launcher.LaunchOption.FullScreen = value;
            OnPropertyChanged();
        }
    }
    public string ServerIP
    {
        get => App.Launcher.LaunchOption.ServerIp;
        set
        {
            App.Launcher.LaunchOption.ServerIp = value;
            OnPropertyChanged();
        }
    }
    public int ServerPort
    {
        get => App.Launcher.LaunchOption.ServerPort;
        set
        {
            App.Launcher.LaunchOption.ServerPort = value;
            OnPropertyChanged();
        }
    }
    public bool IncludedJava
    {
        get => JavaPath == "included";
        set
        {
            JavaPath = value ? "included" : "java";
        }
    }
    
    public string JavaPath
    {
        get => App.Launcher.LaunchOption.JavaPath!;
        set
        {
            App.Launcher.LaunchOption.JavaPath = value;
            OnPropertyChanged(nameof(IncludedJava));
            OnPropertyChanged();
        }
    }
    public bool EnableOverrides
    {
        get => _enableOverrides;
        set
        {
            _enableOverrides = value;
            if (!value)
            {
                SelectedVersion = null;
            }
            OnPropertyChanged(nameof(EnableOverrides));
            OnPropertyChanged(nameof(SelectedVersion));
        }
    }
    

    public ObservableCollection<MVersion> Versions { get; set; } = [];
    public MVersion? SelectedVersion
    {
        get
        {
           return (overrideVersion == null)
                ? null
                : Versions.First(o => o.Id == overrideVersion);
        }
        set
        {
            overrideVersion = value?.Id;
            OnPropertyChanged();
            OnPropertyChanged(nameof(EnableOverrides));
        }
    }
    public void Save()
    {
        LaunchOptions = JObject.FromObject(App.Launcher.LaunchOption); 
        LaunchOptions.Add("overrideVersion",overrideVersion);
        File.WriteAllText(SettingsFile,LaunchOptions.ToString());
    }
    public SettingsPageVM()
    {
        SettingsRead = JObject.Parse(File.ReadAllText(SettingsFile));
        overrideVersion = SettingsRead["overrideVersion"]?.ToString();
        EnableOverrides = SettingsRead["overrideVersion"].ToObject<object>() != null;
        foreach (var metadata in App.Launcher.LocalVersionLoader.GetVersionMetadatas())
        {
            var version = metadata.GetVersion();
            Versions.Add(version);
        }
        OnPropertyChanged(nameof(SelectedVersion));
        Back = new RelayCommand(_ =>
        {
            App.Dispatcher.RunAsync(CoreDispatcherPriority.High, () =>
            {
                Save();
                App.Navigate(typeof(MainPage));
            });
        });

    }
}
