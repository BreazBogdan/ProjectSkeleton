using System.Text.Json.Serialization;

namespace TheAdventure.Models;

// Player stats that persist between runs. This whole object is what gets
// serialised to JSON (see Services/StatisticsStore).
public sealed class GameStatistics
{
    public const int WinDistributionSize = 6;

    public int GamesPlayed { get; set; }
    public int GamesWon { get; set; }
    public int CurrentStreak { get; set; }
    public int MaxStreak { get; set; }

    // Wins solved in 1..6 guesses; index 0 means solved in one.
    public int[] GuessDistribution { get; set; } = new int[WinDistributionSize];

    // Derived, so we don't save it (would just risk going out of sync).
    [JsonIgnore]
    public int WinPercent => GamesPlayed == 0 ? 0 : (int)Math.Round(100.0 * GamesWon / GamesPlayed);

    public void RecordWin(int guessesUsed)
    {
        GamesPlayed++;
        GamesWon++;
        CurrentStreak++;
        MaxStreak = Math.Max(MaxStreak, CurrentStreak);

        int index = guessesUsed - 1;
        if (index >= 0 && index < GuessDistribution.Length)
            GuessDistribution[index]++;
    }

    public void RecordLoss()
    {
        GamesPlayed++;
        CurrentStreak = 0;
    }
}
