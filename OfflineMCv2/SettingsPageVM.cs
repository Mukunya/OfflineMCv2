using System.Xml.Linq;
using Newtonsoft.Json.Linq;
using Windows.UI.Core;
using Microsoft.UI.Composition;

namespace OfflineMCv2;
public class SettingsPageVM:ViewModel
{
    public ICommand Back { get; }
    public const string SettingsFile = "settings.json";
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
    public void Save()
    {
        LaunchOptions = JObject.FromObject(App.Launcher.LaunchOption); 
        File.WriteAllText(SettingsFile,LaunchOptions.ToString());
    }
    public SettingsPageVM()
    {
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
