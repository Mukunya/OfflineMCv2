using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CmlLib.Core.Auth;

namespace OfflineMCv2
{
    public class MainPageVM:ViewModel
    {
        public MSession SelectedAccount => App.Launcher.SelectedAccount ?? new MSession()
        {
            Username = "No accounts",
            UserType = ""
        };
    }
}
