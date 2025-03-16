namespace NUnitTests;

public class Game
{
    private static readonly int FramesCount = 10;
    private readonly List<int> _rolls = new();

    public void Roll(int pins)
    {
        _rolls.Add(pins);
    }

    public int Score()
    {
        var total = 0;
        var frameIndex = 0;

        for (var frame = 0; frame < FramesCount; frame++)
        {
            total += FrameScore(frameIndex);
            frameIndex = NextFrameIndex(frameIndex);
        }

        return total;
    }

    private int FrameScore(int frameIndex)
    {
        if (IsStrike(frameIndex))
            return ScoreStrike(frameIndex);

        if (IsSpare(frameIndex))
            return ScoreSpare(frameIndex);

        return ScoreWithoutBonuses(frameIndex);
    }

    private int NextFrameIndex(int frameIndex)
    {
        if (IsStrike(frameIndex)) return frameIndex + 1;

        return frameIndex + 2;
    }

    private int ScoreStrike(int frameIndex)
    {
        return 10 + _rolls[frameIndex + 1] + _rolls[frameIndex + 2];
    }

    private bool IsStrike(int frameIndex)
    {
        return _rolls[frameIndex] == 10;
    }

    private int ScoreWithoutBonuses(int frameIndex)
    {
        return _rolls[frameIndex] + _rolls[frameIndex + 1];
    }

    private int ScoreSpare(int frameIndex)
    {
        return 10 + _rolls[frameIndex + 2];
    }

    private bool IsSpare(int frameIndex)
    {
        return _rolls[frameIndex] + _rolls[frameIndex + 1] == 10;
    }
}