using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;


Dictionary<string,string> PlatformExecutables = new Dictionary<string,string>()
{
    {"windows","OfflineMCv2.Skia.WPF.exe"},
    {"linux","OfflineMCv2.Skia.Gtk"}
};

Stream? package = null;
string platform = "";
if (OperatingSystem.IsWindows())
    platform ="windows";
if(OperatingSystem.IsLinux())
    platform = "linux";
if (platform == "")
{
    Console.WriteLine("Unsupported platform");
    return;
}

Console.WriteLine("Extracting OfflineMC, this may take a moment.");
Console.WriteLine(platform);
package = Assembly.GetExecutingAssembly().GetManifestResourceStream(platform);
ZipArchive archive = new ZipArchive(package);
foreach (ZipArchiveEntry entry in archive.Entries)
{
    if(entry.FullName.EndsWith('/'))
        continue;
    Directory.CreateDirectory(
        new FileInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "launcher", entry.FullName)).Directory.FullName);
    try
    {
        entry.ExtractToFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "launcher", entry.FullName), false);
    } catch (IOException e){}
    
}

if (platform == "linux")
{
    try
    {
        Process.Start("chmod",
            ["+x", Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "launcher", PlatformExecutables[platform])]);
    } catch {}
    
}
Process.Start(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "launcher", PlatformExecutables[platform]));
