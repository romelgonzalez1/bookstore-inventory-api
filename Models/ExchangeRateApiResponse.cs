namespace bookstore_inventory_api.Models
{
    public class ExchangeRateApiResponse
    {
        public string Base { get; set; } = string.Empty;
        public Dictionary<string, decimal> Rates { get; set; } = new();
    }
}
