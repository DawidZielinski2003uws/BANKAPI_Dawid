using BANKAPI.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BANKAPI.Services
{
    public class PartnerAuthService
    {
        private readonly IHttpClientFactory HttpClientFactory;
        private readonly IConfiguration Configuration;
        private string? CachedToken;

        public PartnerAuthService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            HttpClientFactory = httpClientFactory;
            Configuration = configuration;
        }

        public async Task<HttpClient> GetAuthenticatedClientAsync()
        {
            var client = HttpClientFactory.CreateClient("PartnerApi");

            if (IsTokenExpiredOrMissing(CachedToken))
            {
                CachedToken = await LoginAsync(client);
            }

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", CachedToken);

            return client;
        }

        private async Task<string> LoginAsync(HttpClient client)
        {
            var username = Configuration["PartnerApi:Username"];
            var password = Configuration["PartnerApi:Password"];
            var loginPath = Configuration["PartnerApi:LoginPath"] ?? "api/auth/login";

            var response = await client.PostAsJsonAsync(loginPath, new { username, password });
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Logowanie do API partnera nie powiodło się (HTTP {(int)response.StatusCode}).");

            var loginResult = await response.Content.ReadFromJsonAsync<PartnerLoginResponse>();
            if (loginResult is null || string.IsNullOrEmpty(loginResult.Token))
                throw new Exception("API partnera nie zwróciło poprawnego tokenu.");

            return loginResult.Token;
        }

        private static bool IsTokenExpiredOrMissing(string? token)
        {
            if (string.IsNullOrEmpty(token))
                return true;

            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                return jwt.ValidTo <= DateTime.UtcNow.AddMinutes(1);
            }
            catch
            {
                return true;
            }
        }
    }
}
