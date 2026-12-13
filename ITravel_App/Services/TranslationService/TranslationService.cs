using System.Text.Json;

namespace ITravel_App.Services.TranslationService
{
    public class TranslationService : ITranslationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public TranslationService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> TranslateToGerman(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            var apiKey = _configuration["GoogleTranslate:ApiKey"];

            var url =
                $"https://translation.googleapis.com/language/translate/v2?key={apiKey}";

            var response = await _httpClient.PostAsJsonAsync(url, new
            {
                q = text,
                source = "en",
                target = "de",
                format = "text"
            });

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(result);

            return document.RootElement
                .GetProperty("data")
                .GetProperty("translations")[0]
                .GetProperty("translatedText")
                .GetString() ?? text;
        }
    }
}
