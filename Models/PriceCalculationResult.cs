namespace bookstore_inventory_api.Models
{
    public record PriceCalculationResult(
        int BookId,
        decimal CostUsd,
        decimal ExchangeRate,
        decimal CostLocal,
        int MarginPercentage,
        decimal SellingPriceLocal,
        string Currency,
        DateTime CalculationTimestamp
    );
}
