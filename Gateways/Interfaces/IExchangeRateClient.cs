namespace bookstore_inventory_api.Gateways.Interfaces
{
    public interface IExchangeRateClient
    {
        Task<decimal> GetExchangeRate(string targetCurrency);
    }
}
