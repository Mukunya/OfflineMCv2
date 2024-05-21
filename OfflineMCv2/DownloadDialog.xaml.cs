using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Core;

namespace OfflineMCv2;
public sealed partial class DownloadDialog : ContentDialog
{
    public DownloadDialog()
    {
        this.XamlRoot = App.RootFrame.Content as XamlRoot;
        this.InitializeComponent();
        App.Launcher.FileChanged +=Launcher_FileChanged;
        App.Launcher.ProgressChanged +=Launcher_ProgressChanged;
    }

    private void Launcher_ProgressChanged(object? sender, System.ComponentModel.ProgressChangedEventArgs e)
    {
        App.Dispatcher.RunAsync(CoreDispatcherPriority.High, () =>
            Progress.Value = e.ProgressPercentage
            );
    }

    private void Launcher_FileChanged(object? sender, CmlLib.Core.Downloader.DownloadFileChangedEventArgs e)
    {
        Message.Text = $"[{e.FileKind}] ({e.ProgressedFileCount}/{e.TotalFileCount}) {e.FileName}";
    }

    private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
    }

    private void ContentDialog_SecondaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
    }
}
