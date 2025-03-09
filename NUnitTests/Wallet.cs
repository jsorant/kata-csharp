namespace NUnitTests;

public class Wallet(IRatesProvider ratesProvider, params Stock[] stocks)
{
    private readonly List<Stock> _stocks = stocks.ToList();

    public Wallet Add(params Stock[] stocks)
    {
        return new Wallet(ratesProvider, _stocks.Concat(stocks).ToArray());
    }

    public Amount Value(Currency targetCurrency)
    {
        return _stocks.Aggregate(new Amount(0), (total, stock) =>
        {
            var rate = ratesProvider.Rate(stock.Type, targetCurrency);
            return total.Add(stock.ApplyRate(rate));
        });
    }
}

public record Stock(Quantity Quantity, StockType Type)
{
    public Amount ApplyRate(double rate)
    {
        return Amount.Of(Quantity.Value * rate);
    }
}

public record Quantity(double Value);

public enum StockType
{
    EURO
}

public enum Currency
{
    EURO,
    DOLLAR
}