using NFluent;

namespace Tests;

public class NFluentTests
{
    [Fact]
    public void Test1()
    {
        const int addition = 1 + 2;

        Check.That(addition).IsEqualTo(3);
    }
}
