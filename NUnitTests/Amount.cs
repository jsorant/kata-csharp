namespace NUnitTests;

public record Amount(double Value)
{
    public static Amount Of(double value)
    {
        return new Amount(value);
    }

    public Amount Add(Amount quantity)
    {
        return new Amount(Value + quantity.Value);
    }
}