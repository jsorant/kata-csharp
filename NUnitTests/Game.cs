namespace NUnitTests;

public class Game(int score = 0, int consecutiveMisses = 0)
{
    private const int WinScore = 50;
    private const int NewScoreIfScoreExceeds50 = 25;
    private const int ConsecutiveMissesToLose = 3;

    public bool HasWon()
    {
        return score == WinScore;
    }

    public bool HasLost()
    {
        return consecutiveMisses == ConsecutiveMissesToLose;
    }

    public int Score()
    {
        return score;
    }

    public Game HitPin(params Pin[] pins)
    {
        if (NoPinsHit(pins)) return AddOneMiss();
        if (OnePinHit(pins)) return CalculateScoreForOnePinHit(pins[0]);
        return CalculateScoreForMultiplePinsHit(pins);
    }

    private Game CalculateScoreForOnePinHit(Pin pin)
    {
        var newScore = EnsureScoreDoesNotExceedWinScore(score + pin.Value);
        return new Game(newScore);
    }

    private Game CalculateScoreForMultiplePinsHit(Pin[] pins)
    {
        var newScore = EnsureScoreDoesNotExceedWinScore(score + pins.Length);
        return new Game(newScore);
    }

    private static int EnsureScoreDoesNotExceedWinScore(int newScore)
    {
        return newScore > WinScore ? NewScoreIfScoreExceeds50 : newScore;
    }

    private static bool OnePinHit(Pin[] pins)
    {
        return pins.Length == 1;
    }

    private static bool NoPinsHit(Pin[] pins)
    {
        return pins.Length == 0;
    }

    private Game AddOneMiss()
    {
        return new Game(score, consecutiveMisses + 1);
    }
}

public record Pin(int Value);