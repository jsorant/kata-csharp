using FluentAssertions;

namespace NUnitTests;

public class FluentAssertionsTests
{
    [Test]
    public void Test1()
    {
        const int addition = 1 + 2;
        
        addition.Should().Be(3);
    }
}
