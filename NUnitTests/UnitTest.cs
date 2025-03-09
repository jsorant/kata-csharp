namespace NUnitTests;

public class MolkkyTest
{
    public class Scoring
    {
        [Test]
        public void ShouldHaveAScoreOfZeroForANewGame()
        {
            var game = new Game();

            Assert.That(game.Score, Is.EqualTo(0));
        }

        [Test]
        public void ShouldHaveAScoreOfOneWhenHitPinOne()
        {
            var game = new Game()
                .HitPin(new Pin(1));

            Assert.That(game.Score, Is.EqualTo(1));
        }

        [Test]
        public void ShouldHaveAScoreOfTwoWhenHitPinTwo()
        {
            var game = new Game()
                .HitPin(new Pin(2));

            Assert.That(game.Score, Is.EqualTo(2));
        }

        [Test]
        public void ShouldHaveAScoreOfTwoWhenHitPinOneTwice()
        {
            var game = new Game()
                .HitPin(new Pin(1))
                .HitPin(new Pin(1));

            Assert.That(game.Score, Is.EqualTo(2));
        }

        [Test]
        public void ShouldHaveAScoreOfTwoWhenHit2Pins()
        {
            var game = new Game()
                .HitPin(new Pin(1), new Pin(2));

            Assert.That(game.Score, Is.EqualTo(2));
        }

        [Test]
        public void ShouldHaveAScoreOfFourWhenHit2PinsTwice()
        {
            var game = new Game()
                .HitPin(new Pin(1), new Pin(2))
                .HitPin(new Pin(1), new Pin(2));

            Assert.That(game.Score, Is.EqualTo(4));
        }

        [Test]
        public void ShouldHaveAScoreOf25WhenScoreIsOver50WhileHittingOnePin()
        {
            var game = new Game()
                .HitPin(new Pin(10))
                .HitPin(new Pin(10))
                .HitPin(new Pin(10))
                .HitPin(new Pin(10))
                .HitPin(new Pin(11));

            Assert.That(game.Score, Is.EqualTo(25));
        }

        [Test]
        public void ShouldHaveAScoreOf25WhenScoreIsOver50WhileHittingMultiplePins()
        {
            var game = new Game()
                .HitPin(new Pin(10))
                .HitPin(new Pin(10))
                .HitPin(new Pin(10))
                .HitPin(new Pin(10))
                .HitPin(new Pin(9))
                .HitPin(new Pin(1), new Pin(2));

            Assert.That(game.Score, Is.EqualTo(25));
        }
    }

    public class Winning
    {
        [Test]
        public void ShouldNotWinWhenScoreIsUnder50()
        {
            var game = new Game();

            Assert.That(game.HasWon, Is.False);
        }

        [Test]
        public void ShouldWinWhenScoreIs50()
        {
            var game = new Game().HitPin(new Pin(10))
                .HitPin(new Pin(10))
                .HitPin(new Pin(10))
                .HitPin(new Pin(10))
                .HitPin(new Pin(10));

            Assert.That(game.HasWon, Is.True);
        }
    }

    public class Losing
    {
        [Test]
        public void ShouldNotLoseForANewGame()
        {
            var game = new Game();

            Assert.That(game.HasLost, Is.False);
        }

        [Test]
        public void ShouldLoseIfMissThreeTimesConsecutively()
        {
            var game = new Game()
                .HitPin().HitPin().HitPin();

            Assert.That(game.HasLost, Is.True);
        }

        [Test]
        public void ShouldNotLoseIfMissTwoTimesConsecutively()
        {
            var game = new Game()
                .HitPin().HitPin();

            Assert.That(game.HasLost, Is.False);
        }

        [Test]
        public void ShouldNotLoseIfMissThreeTimesNotConsecutively()
        {
            var game = new Game()
                .HitPin().HitPin().HitPin(new Pin(1)).HitPin();

            Assert.That(game.HasLost, Is.False);
        }
    }
}