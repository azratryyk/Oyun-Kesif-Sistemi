
using System.Text.Json;

namespace NeOynasak.Services
{
    public class RawgService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public RawgService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<JsonDocument> GetGamesAsync(
            int pageSize = 10,
            int page = 1)
        {
            string? apiKey = _configuration["RAWG:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "RAWG API anahtarı bulunamadı.");
            }

            string url =
                $"https://api.rawg.io/api/games?key={apiKey}&page_size={pageSize}&page={page}";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            return JsonDocument.Parse(json);
        }

        public async Task<JsonDocument> SearchGamesAsync(
            string searchTerm,
            int pageSize = 10)
        {
            string? apiKey = _configuration["RAWG:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "RAWG API anahtarı bulunamadı.");
            }

            string encodedSearch =
                Uri.EscapeDataString(searchTerm);

            string url =
                $"https://api.rawg.io/api/games?key={apiKey}&search={encodedSearch}&page_size={pageSize}";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            return JsonDocument.Parse(json);
        }

        public async Task<JsonDocument> GetGameDetailsAsync(int rawgId)
        {
            string? apiKey = _configuration["RAWG:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "RAWG API anahtarı bulunamadı.");
            }

            string url =
                $"https://api.rawg.io/api/games/{rawgId}?key={apiKey}";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            return JsonDocument.Parse(json);
        }
    }
}
