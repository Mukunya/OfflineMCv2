using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Compression;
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

// ReSharper disable InconsistentNaming

namespace OfflineMCv2;
public class VersionsVM : ViewModel
{
    public ObservableCollection<MVersionMetadata> InstalledVersions { get; set; } = [];
    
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
    public ICommand CloseVersionInstaller { get; }
    public ICommand InstallVanillaVersion { get; }
    public ICommand DeleteVersion { get; }
    public ICommand SelectVersion { get; }
    public ICommand FabricInstall { get; }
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
        CloseVersionInstaller = new RelayCommand(_ =>
        {
            VanillaInstallerVisible = false;
            AvailableVersions.Clear();
        });
        InstallVanillaVersion = new RelayCommand(async version =>
        {
            // ReSharper disable once RedundantJumpStatement
            // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if ((version as MVersionMetadata) == null) return;
            VanillaInstallerVisible = false;
            await App.Launcher.InstallVanillaVersion((MVersionMetadata)version, SkipAssets);
            LoadLocalVersions();
            VanillaInstallerVisible = false;
            AvailableVersions.Clear();
        });
        DeleteVersion = new RelayCommand( version =>
        {
            if ((version as MVersionMetadata) == null) return;
            var localVersion = ((MVersionMetadata)version).Path;
            if (App.Launcher.SelectedVersion?.Id == ((MVersionMetadata)version).GetVersion().Id)
            {
                App.Launcher.SelectedVersion = null;
            }
            RecursiveDelete(new FileInfo(localVersion).Directory);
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
            LoadLocalVersions();
        });
        SelectVersion = new RelayCommand(version =>
        {
            App.Launcher.SelectedVersion = (version as MVersionMetadata)?.GetVersion();
            App.Dispatcher.RunAsync(CoreDispatcherPriority.High, () => {
                App.Navigate(typeof(MainPage));
            });
        });
        FabricInstall = new RelayCommand(async _ =>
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
                    ZipFile.ExtractToDirectory(path, ".minecraft");
                }
                else
                {
                    MessageDialog dialog = new MessageDialog("No file selected!", "Error");
                    dialog.ShowAsync();
                }
            }
        });
    }


    private List<MVersionMetadata> mojangVersions = [];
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
        if (VanillaInstallerVisible)
        {
            if (mojangVersions.Count == 0)
            {
                foreach (var version in await App.Launcher.MojangVersionLoader.GetVersionMetadatasAsync())
                {
                    mojangVersions.Add(version);
                }
            }
            foreach (var version in mojangVersions)
            {
                if (!InstalledVersions.Any(o => o.Name == version.Name))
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
        }
        VersionLoaderWorking = false;
    }
}
