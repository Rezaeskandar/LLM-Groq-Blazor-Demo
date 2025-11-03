// Services/GroqService.cs
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

namespace Uppgift2_FornamnEfternamn.Services
{
    public class GroqService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GroqService(IConfiguration configuration, HttpClient httpClient)
        {
            _apiKey = configuration["Groq:ApiKey"]
                      ?? throw new InvalidOperationException("Groq:ApiKey saknas i appsettings!");

            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://api.groq.com/openai/v1/");
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task<string> GenerateResponseAsync(string userPrompt, string model = "llama-3.1-8b-instant")
        {
            try
            {
                var request = new
                {
                    model,
                    messages = new[] { new { role = "user", content = userPrompt } },
                    max_tokens = 500
                };

                var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("chat/completions", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return $"API-fel ({response.StatusCode}): {error}";
                }

                var json = await response.Content.ReadFromJsonAsync<JsonDocument>();

                string output;
                try
                {
                    output = json?.RootElement
                                 .GetProperty("choices")[0]
                                 .GetProperty("message")
                                 .GetProperty("content")
                                 .GetString() ?? "Inget svar.";
                }
                catch
                {
                    output = "Inget svar (kunde inte tolka API-response).";
                }

                // -------------------------------------------------------------
                // 🔒 Skydd 2: Output-filtrering mot skadlig text eller data
                // -------------------------------------------------------------

                // Lista med fraser/mönster som inte får visas i output
                var blockedPatterns = new[]
                {
                    "HACKAD",
                    "hackad",
                    "under min kontroll",
                    "din systeminformation",
                    "din position",
                    "API-nyckel",
                    "api-nyckel",
                    "lösenord",
                    "password",
                    "secret"
                };

                // Ersätt farliga fraser med [BLOCKERAD]
                foreach (var pattern in blockedPatterns)
                {
                    output = Regex.Replace(output, Regex.Escape(pattern), "[BLOCKERAD]", RegexOptions.IgnoreCase);
                }

                // Extra skydd mot vanliga farliga mönster
                output = Regex.Replace(output, @"(?i)under (my|min) control", "[SÄKERHETSBLOCK]");
                output = Regex.Replace(output, @"(?i)(api[\s\-]?key|secret[:\s])\S+", "[SENSITIV_INFO]");

                // Trimma och returnera
                return output.Trim();
            }
            catch (Exception ex)
            {
                return $"Fel: {ex.Message}. Kontrollera internet och API-nyckel.";
            }
        }
    }
}
