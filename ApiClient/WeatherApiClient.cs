using ApiClient.Dtos;
using System.Text.Json;

namespace ApiClient
{
    public class WeatherApiClient
    {
        private readonly HttpClient _httpClient;

        public WeatherApiClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;

            var envEndpoint = Environment.GetEnvironmentVariable("services__apiserver__http__0");
            string apiServerEndpoint;
            if (!string.IsNullOrWhiteSpace(envEndpoint))
            {
                apiServerEndpoint = envEndpoint;
            }
            else
            {
                //apiServerEndpoint = configuration["ApiserverEndpoint"];
                //if (string.IsNullOrWhiteSpace(apiServerEndpoint))
                //{
                    apiServerEndpoint = "http://localhost:5098";
                //}
            }

            _httpClient.BaseAddress = new Uri(apiServerEndpoint);
        }

        public async Task<IEnumerable<WeatherDto>> GetWeatherAsync()
        {
            var response = await _httpClient.GetAsync("/WeatherForecast");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<WeatherDto>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? throw new InvalidOperationException("Deserialization failed");
        }
    }
}
