using System.Net.Http.Headers;
using System.Timers;
using SimuladorAFT.Models;
namespace SimuladorAFT.Services
{



    public class AuthorizationService
    {
        public static string AFT_URL = "http://172.16.30.42:19001/";
        private bool IsRefreshTime = false;
        private readonly object TokenLock;
        private readonly HttpClientHandler Handler;
        public HttpClient Client;
        private readonly string? Scope;
        private readonly GetTokenRequest TokenRequestData;

        private System.Timers.Timer AccessTokenTimer;
        private System.Timers.Timer? RefreshTokenTimer;


        public TokenFromAFT? AccessToken;

        public AuthorizationService(string? scope, string client_id, string client_secret, string grant_type)
        {
            Scope = scope;
            TokenLock = new object();
            Handler = new()
            {
                SslProtocols = System.Security.Authentication.SslProtocols.Tls12,
                ServerCertificateCustomValidationCallback = delegate
                {
                    return true;
                }
            };

            Client = new(Handler)
            {
                Timeout = TimeSpan.FromSeconds(10)
            };

            TokenRequestData = new GetTokenRequest
            {
                scope = scope,
                client_id = client_id,
                client_secret = client_secret,
                grant_type = grant_type
            };
        }

        public async Task Start()
        {
            await this.GetToken();
            this.InitTokenTimers();
        }

        private async Task GetToken()
        {
            Dictionary<string, string> credentials = new Dictionary<string, string>
            {
                {"client_id", this.TokenRequestData.client_id},
                {"client_secret", this.TokenRequestData.client_secret },
                {"scope", this.TokenRequestData.scope },
                {"grant_type", this.TokenRequestData.grant_type }
            };
            FormUrlEncodedContent content = new FormUrlEncodedContent(credentials);

            try
            {
                HttpResponseMessage response = await this.Client.PostAsync($"{AFT_URL}aft-auth/v1/oauth2/token", content);
                var result = await response.Content.ReadFromJsonAsync<TokenFromAFT>();
                this.AccessToken = result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al solicitar JWT Token");
            }
        }

        private void InitTokenTimers()
        {
            int accessTokenInterval = checked((int)this.AccessToken?.expires_in) - 60;
            this.AccessTokenTimer?.Stop();
            this.AccessTokenTimer = new System.Timers.Timer(accessTokenInterval * 1000);
            this.AccessTokenTimer.Elapsed += AccesTokenTick;
            this.AccessTokenTimer.AutoReset = false;
            this.AccessTokenTimer.Start();
        }

        private void AccesTokenTick(object? sender, ElapsedEventArgs e)
        {
            lock (TokenLock)
            {
                this.AccessTokenTimer = null;
            }
        }

        public string GetTokenForHeader()
        {
            if (this.AccessToken is not null)
            {
                return this.AccessToken.access_token;
            } 
            else
            {
                this.GetToken();
                this.InitTokenTimers();
                return this.AccessToken!.access_token;
            }
        }

    }
}


