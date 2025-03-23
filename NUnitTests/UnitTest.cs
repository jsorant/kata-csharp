namespace NUnitTests;

public class RomanCalculatorTest
{
    [TestCase<string, string, string>("I", "I", "II")]
    [TestCase<string, string, string>("I", "II", "III")]
    [TestCase<string, string, string>("II", "II", "IV")]
    [TestCase<string, string, string>("II", "III", "V")]
    [TestCase<string, string, string>("IV", "I", "V")]
    [TestCase<string, string, string>("III", "III", "VI")]
    [TestCase<string, string, string>("V", "I", "VI")]
    [TestCase<string, string, string>("IV", "II", "VI")]
    [TestCase<string, string, string>("IX", "I", "X")]
    [TestCase<string, string, string>("X", "VI", "XVI")]
    public void ShouldAddRomanNumbers(string firstRomanNumber, string secondRomanNumber, string expectedResult)
    {
        Assert.That(RomanCalculator.Add(firstRomanNumber, secondRomanNumber),
            Is.EqualTo(expectedResult));

        Assert.That(RomanCalculator.Add(secondRomanNumber, firstRomanNumber),
            Is.EqualTo(expectedResult));
    }
}