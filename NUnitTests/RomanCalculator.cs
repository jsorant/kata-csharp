namespace NUnitTests;

public class RomanCalculator
{
    private static readonly List<Conversion> Conversions =
    [
        new("IV", "IIII"),
        new("V", "IIIII"),
        new("IX", "IIIIIIIII"),
        new("X", "IIIIIIIIII")
    ];

    private static readonly List<Conversion> ReversedConversions =
    [
        new("X", "IIIIIIIIII"),
        new("IX", "IIIIIIIII"),
        new("V", "IIIII"),
        new("IV", "IIII"),
        new("I", "I")
    ];

    public static string Add(string firstRomanNumber, string secondRomanNumber)
    {
        var firstFlatten = FlattenRomanNumber(firstRomanNumber);
        var secondFlatten = FlattenRomanNumber(secondRomanNumber);

        var concatenatedAndFlatten = firstFlatten + secondFlatten;

        return UnFlatten(concatenatedAndFlatten);
    }

    private static string UnFlatten(string flattenRoman)
    {
        var remainingFlatten = flattenRoman;
        var result = "";

        ReversedConversions.ForEach(conversion =>
        {
            while (remainingFlatten.StartsWith(conversion.FlattenValue))
            {
                result += conversion.Roman;
                remainingFlatten = remainingFlatten.Substring(conversion.FlattenValue.Length);
            }
        });

        return result.Length == 0 ? flattenRoman : result;
    }

    private static string FlattenRomanNumber(string romanNumber)
    {
        var remainingRoman = romanNumber;
        var result = "";

        do
        {
            Conversions.ForEach(conversion =>
            {
                while (remainingRoman.StartsWith(conversion.Roman))
                {
                    result += conversion.FlattenValue;
                    remainingRoman = remainingRoman.Substring(conversion.Roman.Length);
                }
            });
        } while (IsFullyFlatten(result));

        if (result.Length == 0) return romanNumber;

        if (remainingRoman.Length > 0) result += remainingRoman;

        return result;
    }

    private static bool IsFullyFlatten(string flattenRoman)
    {
        return flattenRoman.Replace("I", "").Length > 0;
    }
}

public record Conversion(string Roman, string FlattenValue)
{
}