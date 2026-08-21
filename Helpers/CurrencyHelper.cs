namespace bookstore_inventory_api.Helpers
{
    public class CurrencyHelper
    {
        private static readonly Dictionary<string, string> CountryToCurrency = new(StringComparer.OrdinalIgnoreCase)
        {
            { "ES", "EUR" }, // España -> Euro
            { "US", "USD" }, // Estados Unidos -> Dólar
            { "VE", "VES" }, // Venezuela -> Bolívar
            { "MX", "MXN" }, // México -> Peso Mexicano
            { "CO", "COP" }, // Colombia -> Peso Colombiano
            { "AR", "ARS" }, // Argentina -> Peso Argentino
            { "BR", "BRL" }, // Brasil -> Real
            { "GB", "GBP" }  // Reino Unido -> Libra Esterlina
        };

        public static string GetCurrencyCode(string countryCode)
        {
            return CountryToCurrency.TryGetValue(countryCode, out var currency) ? currency : "USD";
        }
    }
}
