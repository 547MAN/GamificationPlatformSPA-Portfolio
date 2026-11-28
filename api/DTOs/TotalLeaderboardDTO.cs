namespace GamificationPlatform.DTOs
{
    // The Core Leaderboard across all Core Challenges.
    public class TotalLeaderboardDTO
    {
        public List<TotalLeaderboardEntryDTO> Entries { get; set; } = new();
    }

    // One user's combined result on the Core Challenges.
    public class TotalLeaderboardEntryDTO
    {
        public int Rank { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public double TotalPoints { get; set; }
        public int CoreChallengesCompleted { get; set; }
        public int TotalTimeSeconds { get; set; }
    }
}
