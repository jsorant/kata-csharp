namespace NUnitTests;

public class BowlingTest
{
    private Game _game = new();

    [SetUp]
    public void InitializeGame()
    {
        _game = new Game();
    }

    [Test]
    public void ShouldScoreZeroForAGutterGame()
    {
        MakeRolls(0, 20);

        Assert.That(_game.Score(), Is.EqualTo(0));
    }

    [Test]
    public void ShouldScore20ForAGameOfOnes()
    {
        MakeRolls(1, 20);

        Assert.That(_game.Score(), Is.EqualTo(20));
    }

    [Test]
    public void ShouldScoreASpare()
    {
        _game.Roll(5);
        _game.Roll(5);
        _game.Roll(2);
        MakeRolls(0, 17);

        Assert.That(_game.Score(), Is.EqualTo(14));
    }

    [Test]
    public void ShouldScoreAStrike()
    {
        _game.Roll(10);
        _game.Roll(2);
        _game.Roll(2);
        MakeRolls(0, 16);

        Assert.That(_game.Score(), Is.EqualTo(18));
    }

    private void MakeRolls(int pins, int rollsCount)
    {
        for (var i = 0; i < rollsCount; i++) _game.Roll(pins);
    }
}