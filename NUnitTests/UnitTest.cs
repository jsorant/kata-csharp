namespace NUnitTests;

public class WalletTest
{
    private IRatesProvider _ratesProvider = new InMemoryRatesProvider();

    [SetUp]
    public void Setup()
    {
        _ratesProvider = new InMemoryRatesProvider();
    }

    [Test]
    public void ShouldBeValuatedToZeroWhenEmpty()
    {
        Assert.That(EmptyWallet().Value(Currency.EURO), Is.EqualTo(Amount.Of(0)));
    }

    [Test]
    public void ShouldBeValuatedTo1EuroWhenHasOneStockOf1Euro()
    {
        var wallet = EmptyWallet().Add(StockOfOneEuro());
        Assert.That(wallet.Value(Currency.EURO), Is.EqualTo(Amount.Of(1)));
    }

    [Test]
    public void ShouldBeValuatedTo2EurosWhenHasTwoStocksOf1Euro()
    {
        var wallet = EmptyWallet().Add(StockOfOneEuro(), StockOfOneEuro());
        Assert.That(wallet.Value(Currency.EURO), Is.EqualTo(Amount.Of(2)));
    }

    [Test]
    public void ShouldBeValuatedTo2DollarsWhenHasOneStocksOf1EuroAndOneEuroEquals2Dollars()
    {
        var wallet = EmptyWallet().Add(StockOfOneEuro());
        Assert.That(wallet.Value(Currency.DOLLAR), Is.EqualTo(Amount.Of(2)));
    }

    private static Stock StockOfOneEuro()
    {
        return new Stock(new Quantity(1), StockType.EURO);
    }

    private Wallet EmptyWallet()
    {
        return new Wallet(_ratesProvider);
    }
}

public class InMemoryRatesProvider : IRatesProvider
{
    public double Rate(StockType from, Currency to)
    {
        return to == Currency.EURO ? 1 : 2;
    }
}