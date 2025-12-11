using System.Text;

namespace CalorieTracker.Services.FatSecretAPI
{
    public class FatSecretTokenService
    {
        private readonly string _clientId = "";
        private readonly string _clientSecret = "";

        public FatSecretTokenService(string clientId, string clientSecret)
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
            
            // _clientId = config["FatSecret:ClientId"];
            // _clientSecret = config["FatSecret:ClientSecret"];
        }

        public async Task<string> Generate()
        {
            var client = new HttpClient();

            var byteArray = Encoding.ASCII.GetBytes($"{_clientId}:{_clientSecret}");
            client.DefaultRequestHeaders.Authorization = new
                System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

            var values = new Dictionary<string, string> {
                { "scope", "premier" },
                { "grant_type", "client_credentials" }
            };
                
            var content = new FormUrlEncodedContent(values);
            var response = await client.PostAsync("https://oauth.fatsecret.com/connect/token", content);

            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"FatSecret error: {response.StatusCode}, content: {responseString}");
            }

            var json = System.Text.Json.JsonDocument.Parse(responseString);
            string accessToken = json.RootElement.GetProperty("access_token").GetString();

            return accessToken;
        }
    }
}
