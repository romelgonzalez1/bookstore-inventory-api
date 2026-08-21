using bookstore_inventory_api.Gateways.Interfaces;
using bookstore_inventory_api.Models;

namespace bookstore_inventory_api.Gateways
{
    public class ExchangeRateClient : IExchangeRateClient
    {

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public ExchangeRateClient(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        private static readonly Dictionary<string, decimal> FallbackRates = new(StringComparer.OrdinalIgnoreCase)
        {
            { "EUR", 0.85m },
            { "VES", 780.0m },
            { "MXN", 17.0m },
            { "USD", 1.0m },
            { "COP", 3059.0m }
        };


        public async Task<decimal> GetExchangeRate(string targetCurrency)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ExchangeRateApiResponse>(_config["exchangerateApiUrl"]);

                if (response != null && response.Rates.TryGetValue(targetCurrency, out var rate))
                {
                    return rate;
                }

                return GetFallbackRate(targetCurrency);
            }
            catch
            {
                return GetFallbackRate(targetCurrency);
            }
        }

        private decimal GetFallbackRate(string targetCurrency)
        {
            return FallbackRates.TryGetValue(targetCurrency, out var rate) ? rate : 1.0m;
        }

    }
}
