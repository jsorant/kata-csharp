namespace NUnitTests;

public interface IRatesProvider
{
    double Rate(StockType from, Currency to);
}