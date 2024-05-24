using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using Windows.Storage.Pickers;
using Windows.System;
using Windows.UI.Core;
using Windows.UI.Popups;
using CmlLib.Core.Downloader;
using CmlLib.Core.Version;
using CmlLib.Core.VersionMetadata;
using Microsoft.UI.Input;
using Windows.Storage.Pickers.Provider;
using Windows.Storage.Streams;
using Newtonsoft.Json.Linq;
using Windows.Media.Protection.PlayReady;
using Windows.Foundation;


// ReSharper disable InconsistentNaming

namespace OfflineMCv2;
public class VersionsVM : ViewModel
{
    public ObservableCollection<MVersionMetadata> InstalledVersions { get; set; } = [];
    
    private bool _FabricInstallerVisible = false;
    
    public bool FabricInstallerVisible
    {
        get => _FabricInstallerVisible;
        set
        {
            _FabricInstallerVisible = value;
            OnPropertyChanged();
        }
    }
    
    public ObservableCollection<string> FabricInstallerGameVersions { get; set; } = [];
    public ObservableCollection<string> FabricInstallerFabricVersions { get; set; } = [];
    private string? _SelectedGameVersion;
    
    public string? SelectedGameVersion
    {
        get => _SelectedGameVersion;
        set
        {
            _SelectedGameVersion = value;
            ReloadFabricVersions();
            OnPropertyChanged();
        }
    }
    private string? _SelectedFabricVersion;
    
    public string? SelectedFabricVersion
    {
        get => _SelectedFabricVersion;
        set
        {
            _SelectedFabricVersion = value;
            OnPropertyChanged();
        }
    }

    private bool _VanillaInstallerVisible = false;
    public bool VanillaInstallerVisible
    {
        get => _VanillaInstallerVisible;
        set
        {
            _VanillaInstallerVisible = value;
            OnPropertyChanged();
        }
    }
    public ObservableCollection<MVersionMetadata> AvailableVersions { get; set; } = [];

    private bool _OldVisible  = false;
    public bool OldVisible
    {
        get => _OldVisible;
        set
        {
            _OldVisible = value;
            OnPropertyChanged();
            ShowAvailableVersions();
        }
    }
    private bool _SnapshotsVisible = false;
    public bool SnapshotsVisible
    {
        get => _SnapshotsVisible;
        set
        {
            _SnapshotsVisible = value;
            OnPropertyChanged();
            ShowAvailableVersions();
        }
    }
    private bool _VersionLoaderWorking = false;
    
    public bool VersionLoaderWorking
    {
        get => _VersionLoaderWorking;
        set
        {
            _VersionLoaderWorking = value;
            OnPropertyChanged();
        }
    }
    
    private bool _SkipAssets = false;
    
    public bool SkipAssets
    {
        get => _SkipAssets;
        set
        {
            _SkipAssets = value;
            OnPropertyChanged();
        }
    }
    
    public ICommand OpenVanillaVersionInstaller { get; }
    public ICommand OpenFabricVersionInstaller { get; }
    public ICommand CloseVersionInstaller { get; }
    public ICommand InstallVanillaVersion { get; }
    public ICommand InstallFabricVersion { get; }
    public ICommand DeleteVersion { get; }
    public ICommand SelectVersion { get; }
    public ICommand ModpackInstall { get; }
    public VersionsVM()
    {
        LoadLocalVersions();
        OpenVanillaVersionInstaller = new RelayCommand(_ =>
        {
            VanillaInstallerVisible = true;
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
            ShowAvailableVersions();
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
        });
        OpenFabricVersionInstaller = new RelayCommand(_ =>
        {
            FabricInstallerVisible = true;
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
            ShowAvailableVersions();
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
        });
        CloseVersionInstaller = new RelayCommand(_ =>
        {
            VanillaInstallerVisible = false;
            FabricInstallerVisible = false;
            FabricInstallerFabricVersions.Clear();
            FabricInstallerGameVersions.Clear();
            AvailableVersions.Clear();
        });
        InstallVanillaVersion = new RelayCommand(async version =>
        {
            // ReSharper disable once RedundantJumpStatement
            // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if ((version as MVersionMetadata) == null) return;
            VanillaInstallerVisible = false;
            await App.Launcher.InstallVersion((MVersionMetadata)version, SkipAssets);
            LoadLocalVersions();
            AvailableVersions.Clear();
        });
        InstallFabricVersion = new RelayCommand(async (_) =>
        {
            if (SelectedFabricVersion == null || SelectedGameVersion == null)
                return;
            FabricInstallerVisible = false;
            await App.Launcher.InstallVersion(mojangVersions.First(o => o.Name == SelectedGameVersion), SkipAssets);
            await App.Launcher.InstallVersion(fabricVersions.First(o=>o.Name == "fabric-loader-"+SelectedFabricVersion+"-"+SelectedGameVersion), SkipAssets);
            LoadLocalVersions();
            SelectedFabricVersion = null;
            SelectedGameVersion = null;
            FabricInstallerFabricVersions.Clear();
            FabricInstallerGameVersions.Clear();
        });
        DeleteVersion = new RelayCommand( version => deleteVersion(version as MVersionMetadata));
        SelectVersion = new RelayCommand(version =>
        {
            App.Launcher.SelectedVersion = (version as MVersionMetadata)?.GetVersion();
            App.Dispatcher.RunAsync(CoreDispatcherPriority.High, () => {
                App.Navigate(typeof(MainPage));
            });
        });
        ModpackInstall = new RelayCommand(async _ =>
        {
            if (InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Shift).HasFlag(CoreVirtualKeyStates.Down))
            {
                FileOpenPicker picker = new FileOpenPicker();
                picker.SuggestedStartLocation = PickerLocationId.Downloads;
                picker.FileTypeFilter.Add(".zip");
                StorageFile pickedFile = await picker.PickSingleFileAsync();
                if (pickedFile != null)
                {
                    var path = pickedFile.Path;
                    if (Directory.Exists(Path.Combine(App.Launcher.Path.BasePath, "mods")))
                    {
                        RecursiveDelete(new DirectoryInfo(Path.Combine(App.Launcher.Path.BasePath, "mods")));
                    }
                    
                    ZipFile.ExtractToDirectory(path, ".minecraft");
                }
                else
                {
                    MessageDialog m = new MessageDialog("Please select a file", "Error");
                    m.ShowAsync();
                }
            }
            else
            {
                try
                {
                    FileOpenPicker picker = new FileOpenPicker();
                    picker.SuggestedStartLocation = PickerLocationId.Downloads;
                    picker.FileTypeFilter.Add(".mrpack");
                    StorageFile pickedFile = await picker.PickSingleFileAsync();
                    if (pickedFile != null)
                    {
                        var path = pickedFile.Path;
                        var cd = Directory.GetCurrentDirectory();
                        Directory.CreateDirectory("tmp");
                        var temp = cd + "/tmp";
                        var overrides = temp + "/overrides";
                        ZipFile.ExtractToDirectory(path, temp);
                        JObject json = JObject.Parse(File.ReadAllText(temp + "/modrinth.index.json"));
                        IAsyncOperation<ContentDialogResult> operation = new DownloadDialog().ShowAsync();
                        int i = 0;
                        using (WebClient client = new WebClient())
                        {
                            client.DownloadProgressChanged += (sender, args) =>
                                App.Launcher.Downloader_ChangeProgress(null, args);
                            ;
                            foreach (JObject item in json["files"])
                            {
                                App.Launcher.Downloader_ChangeFile(new DownloadFileChangedEventArgs(MFile.Resource, null,
                                    item["path"].ToString(), json["files"].Count(), i));
                                Directory.CreateDirectory(
                                    new FileInfo(Path.Combine(cd, ".minecraft", item["path"].ToString())).Directory
                                        .FullName);
                                await client.DownloadFileTaskAsync(new Uri(item["downloads"][0].ToString()),
                                    Path.Combine(cd, ".minecraft", item["path"].ToString()));
                                i++;
                            }
                        }
                        
                        try
                        {
                            operation.Cancel();
                        }
                        catch
                        {
                        }
                        
                        var fv = (await App.Launcher.FabricVersionLoader.GetVersionMetadatasAsync()).First(o =>
                            o.Name.Split("-")[3] == json["dependencies"]["minecraft"].ToString());
                        await App.Launcher.InstallVersion(fv, false);
                        if (Directory.Exists(overrides))
                        {
                            foreach (DirectoryInfo item in new DirectoryInfo(overrides).EnumerateDirectories())
                            {
                                var dest = cd + "/.minecraft/" + item.Name;
                                if (Directory.Exists(dest))
                                {
                                    RecursiveDelete(new DirectoryInfo(dest));
                                }
                                
                                DirectoryCopy(overrides + "/" + item.Name, dest, true);
                            }
                        }
                        
                        RecursiveDelete(new DirectoryInfo(temp));
                    }
                    else
                    {
                        MessageDialog m = new MessageDialog("Please select a file", "Error");
                        m.ShowAsync();
                    }
                } catch (Exception ex) {
                    MessageDialog m = new MessageDialog(ex.ToString(), "Something happened");
                    m.ShowAsync();
                }
            }
        });
    }
    private void deleteVersion(MVersionMetadata? version)
    {
        if (version == null) return;
        var localVersion = version.Path;
        if (App.Launcher.SelectedVersion?.Id == version.GetVersion().Id)
        {
            App.Launcher.SelectedVersion = null;
        }
        RecursiveDelete(new FileInfo(localVersion).Directory);
        
        LoadLocalVersions();
    }
    void RecursiveDelete(DirectoryInfo baseDir)
    {
        if (!baseDir.Exists)
            return;
        
        foreach (var dir in baseDir.EnumerateDirectories())
        {
            RecursiveDelete(dir);
        }
        
        try
        {
            baseDir.Delete(true);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex+"fallosz");
        }
    }
    private static void DirectoryCopy(string sourceDirName, string destDirName,
        bool copySubDirs)
    {
        // Get the subdirectories for the specified directory.
        DirectoryInfo dir = new DirectoryInfo(sourceDirName);
        
        if (!dir.Exists)
        {
            throw new DirectoryNotFoundException(
                "Source directory does not exist or could not be found: "
                + sourceDirName);
        }
        
        DirectoryInfo[] dirs = dir.GetDirectories();
        // If the destination directory doesn't exist, create it.
        if (!Directory.Exists(destDirName))
        {
            Directory.CreateDirectory(destDirName);
        }
        
        // Get the files in the directory and copy them to the new location.
        FileInfo[] files = dir.GetFiles();
        foreach (FileInfo file in files)
        {
            string temppath = Path.Combine(destDirName, file.Name);
            file.CopyTo(temppath, false);
        }
        
        // If copying subdirectories, copy them and their contents to new location.
        if (copySubDirs)
        {
            foreach (DirectoryInfo subdir in dirs)
            {
                string temppath = Path.Combine(destDirName, subdir.Name);
                DirectoryCopy(subdir.FullName, temppath, copySubDirs);
            }
        }
    }
    private List<MVersionMetadata> mojangVersions = [];
    private List<MVersionMetadata> fabricVersions = [];
    private void LoadLocalVersions()
    {
        App.Dispatcher.RunAsync(CoreDispatcherPriority.High, () =>
        {
            InstalledVersions.Clear();
            foreach (var version in App.Launcher.LocalVersionLoader.GetVersionMetadatas())
            {
                InstalledVersions.Add(version);
            }
        });
    }
    
    private async Task ShowAvailableVersions()
    {
        VersionLoaderWorking = true;
        AvailableVersions.Clear();
        if (mojangVersions.Count == 0)
        {
            foreach (var version in await App.Launcher.MojangVersionLoader.GetVersionMetadatasAsync())
            {
                mojangVersions.Add(version);
            }
        }
        if (VanillaInstallerVisible)
        {
            foreach (var version in mojangVersions)
            {
                switch (version.MType)
                {
                    case MVersionType.OldAlpha:
                    case MVersionType.OldBeta:
                        if (OldVisible)
                        {
                            AvailableVersions.Add(version);
                        }
                        break;
                    case MVersionType.Snapshot:
                        if (SnapshotsVisible)
                        {
                            AvailableVersions.Add(version);
                        }
                        break;
                    case MVersionType.Release:
                    case MVersionType.Custom:
                        AvailableVersions.Add(version);
                        break;
                }
            }
        }
        if (FabricInstallerVisible)
        {
            if (fabricVersions.Count == 0)
            {
                fabricVersions.AddRange(await App.Launcher.FabricVersionLoader.GetVersionMetadatasAsync());
            }
            FabricInstallerGameVersions.Clear();
            FabricInstallerGameVersions.AddRangeDistinct(fabricVersions.ConvertAll(o => o.Name.Split('-')[3]));
            SelectedGameVersion = FabricInstallerGameVersions.First();
        }
        VersionLoaderWorking = false;
    }
    
    private void ReloadFabricVersions()
    {
        SelectedFabricVersion = null!;
        FabricInstallerFabricVersions.Clear();
        FabricInstallerFabricVersions.AddRangeDistinct(fabricVersions.Where(o => o.Name.Split('-')[3] == SelectedGameVersion).ToList().ConvertAll(o=>o.Name.Split('-')[2]));
        SelectedFabricVersion = FabricInstallerFabricVersions.FirstOrDefault();
    }
}
