using System.Text;

namespace NUnitTests;

public abstract class RomanNumerals
{
    private static readonly List<Conversion> Conversions =
    [
        new(5, "V"),
        new(4, "IV"),
        new(1, "I")
    ];

    public static string ToRoman(int arabic)
    {
        var builder = new StringBuilder();

        foreach (var conversion in Conversions)
            while (arabic >= conversion.Arabic)
            {
                builder.Append(conversion.Roman);
                arabic -= conversion.Arabic;
            }

        return builder.ToString();
    }
}

internal record Conversion(int Arabic, string Roman)
{
}