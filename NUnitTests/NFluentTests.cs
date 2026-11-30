using NFluent;

namespace NUnitTests;

public class NFluentTests
{
    [Test]
    public void Test1()
    {
        const int addition = 1 + 2;

        Check.That(addition).IsEqualTo(3);
    }
}
