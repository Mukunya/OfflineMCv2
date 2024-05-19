using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using Windows.Security.Authentication.Identity.Core;
using Windows.UI.Core;
using CmlLib.Core.Auth;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Identity.Client;

namespace OfflineMCv2
{
    public class AccountsVM: ViewModel
    {
        public ObservableCollection<MSession> Accounts { get; set; } = [];
        private bool _OfflineAccountDialogOpen = false;
        
        public bool OfflineAccountDialogOpen
        {
            get => _OfflineAccountDialogOpen;
            set
            {
                _OfflineAccountDialogOpen = value;
                OnPropertyChanged();
            }
        }
        private string _OfflineAccountName = string.Empty;
        
        public string OfflineAccountName
        {
            get { return _OfflineAccountName; }
            set
            {
                _OfflineAccountName = value;
                OnPropertyChanged();
            }
        }
        public ICommand ToggleOfflineDialog { get; }
        public ICommand AddOfflineAccount { get; }
        public ICommand MicrosoftAccount { get; }
        public ICommand DeleteAccount { get; }
        public ICommand ChooseAccount { get; }
        
        public AccountsVM()
        {
            ToggleOfflineDialog = new RelayCommand(_ =>
            {
                OfflineAccountDialogOpen = !OfflineAccountDialogOpen;
                OfflineAccountName = "";
            });
            AddOfflineAccount = new RelayCommand(_ =>
            {
                if (OfflineAccountName == "" || OfflineAccountName.Contains(' ')) return;
                Accounts.Add(new MSession(OfflineAccountName,"offline_token", Guid.NewGuid().ToString()) {UserType = "Offline"});
                OfflineAccountDialogOpen = false;
                OfflineAccountName = "";
                File.WriteAllText("accounts.json",JsonConvert.SerializeObject(Accounts.ToArray()));
            });
            DeleteAccount = new RelayCommand(p =>
            {

                MSession? a = p as MSession;
                if (App.Launcher.SelectedAccount.UUID == a.UUID)
                {
                    App.Launcher.SelectedAccount = null;
                }
                if (a != null)
                {
                    Accounts.Remove(a);
                    File.WriteAllText("accounts.json", JsonConvert.SerializeObject(Accounts.ToArray()));
                }

            });
            ChooseAccount = new RelayCommand(p =>
            {
                App.Launcher.SelectedAccount = p as MSession;
                App.Dispatcher.RunAsync(CoreDispatcherPriority.High,()=>{
                    App.RootFrame.Navigate(typeof(MainPage));
                });
               
            });
            if (File.Exists("accounts.json"))
            {
                using (Stream s = File.OpenRead("accounts.json"))
                {
                    MSession[] sessions = JsonConvert.DeserializeObject<MSession[]>(s.ReadToEnd());
                    Accounts.Clear();
                    foreach (var session in sessions)
                    {
                        Accounts.Add(session);
                    }
                }
            }
            MicrosoftAccount = new RelayCommand(_ =>
            {
                try
                {
                    var app = PublicClientApplicationBuilder
                        .Create("ee9bdcbc-f46d-48b0-ad32-7484d194fba1")
                        .WithAuthority("https://login.microsoftonline.com/consumers")
                        .WithRedirectUri("http://localhost")
                        .Build();

                    var result = app.AcquireTokenInteractive(new string[] { "XboxLive.signin" })
                        .WithUseEmbeddedWebView(false) 
                        .ExecuteAsync()
                        .GetAwaiter()
                        .GetResult();
                    
                    using HttpClient client = new HttpClient();
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var authPayload = new
                    {
                        Properties = new
                        {
                            AuthMethod = "RPS",
                            SiteName = "user.auth.xboxlive.com",
                            RpsTicket = $"d={result.AccessToken}"
                        },
                        RelyingParty = "http://auth.xboxlive.com",
                        TokenType = "JWT"
                    };

                    var response = client.PostAsync(
                        "https://user.auth.xboxlive.com/user/authenticate",
                        new StringContent(JsonConvert.SerializeObject(authPayload), Encoding.UTF8, "application/json")
                    ).Result;

                    response.EnsureSuccessStatusCode();
                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    var responseObject = JObject.Parse(responseContent);
                    string xbl = responseObject["Token"].ToString();
                    string uhs = responseObject["DisplayClaims"]["xui"][0]["uhs"].ToString();

                    var xstsPayload = new
                    {
                        Properties = new
                        {
                            SandboxId = "RETAIL",
                            UserTokens = new[] { xbl }
                        },
                        RelyingParty = "rp://api.minecraftservices.com/",
                        TokenType = "JWT"
                    };

                    response = client.PostAsync(
                        "https://xsts.auth.xboxlive.com/xsts/authorize",
                        new StringContent(JsonConvert.SerializeObject(xstsPayload), Encoding.UTF8, "application/json")
                    ).Result;

                    response.EnsureSuccessStatusCode();
                    responseContent = response.Content.ReadAsStringAsync().Result;
                    responseObject = JObject.Parse(responseContent);
                    string xsts = responseObject["Token"].ToString();

                    var loginPayload = new
                    {
                        identityToken = $"XBL3.0 x={uhs};{xsts}"
                    };

                    response = client.PostAsJsonAsync("https://api.minecraftservices.com/authentication/login_with_xbox", loginPayload).Result;
                    response.EnsureSuccessStatusCode();
                    responseContent = response.Content.ReadAsStringAsync().Result;
                    responseObject = JObject.Parse(responseContent);
                    string mctoken = responseObject["access_token"].ToString();

                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", mctoken);
                    response = client.GetAsync("https://api.minecraftservices.com/minecraft/profile").Result;
                    responseContent = response.Content.ReadAsStringAsync().Result;

                    if (JObject.Parse(responseContent).ContainsKey("error"))
                    {
                        throw new Exception("Minecraft authentication failed");
                    }

                    string name = JObject.Parse(responseContent)["name"].ToString();
                    string uuid = JObject.Parse(responseContent)["id"].ToString();
                    Console.WriteLine("Microsoft authentication successful");

                    var session = new MSession(name, mctoken, uuid){UserType = "Microsoft"};
                    Accounts.Add(session);
                    File.WriteAllText("accounts.json", JsonConvert.SerializeObject(Accounts.ToArray()));
                    //logged in
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
               
            });
        }


    }
}
