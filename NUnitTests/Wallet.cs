namespace NUnitTests;

public class Wallet(IRateProvider rateProvider, params Stock[] stocks)
{
    private readonly List<Stock> _stocks = new(stocks);

    public double Value(Currency currency)
    {
        return _stocks.Aggregate(0D, (total, stock) =>
        {
            var rate = rateProvider.Rate(stock.Type, currency);
            return total + stock.Quantity * rate;
        });
    }
}

public enum Currency
{
    Euro,
    Dollar
}

public record Stock(double Quantity, StockType Type);

public enum StockType
{
    Euro
}