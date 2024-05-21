using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Windows.UI.Core;

namespace OfflineMCv2;
public class ConsoleViewModel:ViewModel
{
    public ObservableCollection<string> Messages { get; set; } = [];
    private bool running = true;
    
    public ConsoleViewModel()
    {
        App.Launcher.OutputReceived += Launcher_OutputReceived;
        App.Launcher.Exited += Launcher_Exited;
        Task.Run(async () =>
        {
            while (running)
            {
                if (messages.TryDequeue(out string e))
                {
                    lastmessage += e;
                    if (!lastmessage.Trim().StartsWith("<log4j:Event"))
                    {
                        write(lastmessage);
                        lastmessage = "";
                    }
                    if (lastmessage.Trim().StartsWith("<log4j:Event") && lastmessage.Trim().EndsWith("</log4j:Event>"))
                    {
                        foreach (var logevent in lastmessage.Split("</log4j:Event>"))
                        {
                            if (logevent.Trim() == "") continue;
                            XElement log = XElement.Parse((logevent + "</log4j:Event>").Replace("log4j:", ""));
                            string output = $"{DateTime.UnixEpoch.AddMilliseconds(long.Parse(log.Attribute(XName.Get("timestamp")).Value))} |" +
                                            $" {log.Attribute(XName.Get("level")).Value}: [{log.Attribute(XName.Get("thread")).Value}] " +
                                            $"{log.Value}";
                            log = null!;
                            if (!output.Contains("Missing sound for event"))
                            {
                                write(output);
                                await Task.Delay(35);
                            }
                        }
                        lastmessage = "";
                    }
                }
                else
                {
                    await Task.Delay(20);
                }
            }
        });
    }

    private void Launcher_Exited(object? sender, EventArgs e)
    {
        running = false;
        try
        {
            Messages.Clear();
        } catch{}
        
    }

    private string lastmessage = "";
    Queue<string> messages = [];

    private void Launcher_OutputReceived(object? sender, string e)
    {
        try
        {
            messages.Enqueue(e);
        } catch {}
        
    }
    
    private void write(string s)
    {
        App.Dispatcher.RunAsync(CoreDispatcherPriority.High, () =>
        {
            Messages.Insert(0,s);
            //Messages.Add(s);
        });
    }
}
