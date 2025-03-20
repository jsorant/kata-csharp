namespace NUnitTests;

public class RomanNumeralsTest
{
    [Test]
    [TestCase(1, "I")]
    [TestCase(2, "II")]
    [TestCase(3, "III")]
    [TestCase(4, "IV")]
    [TestCase(5, "V")]
    [TestCase(6, "VI")]
    [TestCase(7, "VII")]
    public void ShouldConvertToRoman(int arabic, string expectedRoman)
    {
        Assert.That(RomanNumerals.ToRoman(arabic), Is.EqualTo(expectedRoman));
    }
}