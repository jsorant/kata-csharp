using FluentAssertions;

namespace Tests;

public class FluentAssertionsTests
{
    [Fact]
    public void Test1()
    {
        const int addition = 1 + 2;
        
        addition.Should().Be(3);
    }
}
