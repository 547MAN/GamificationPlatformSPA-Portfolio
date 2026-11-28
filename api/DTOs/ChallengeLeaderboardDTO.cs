namespace GamificationPlatform.DTOs
{
    // The leaderboard for one challenge.
    public class ChallengeLeaderboardDTO
    {
        public int ChallengeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int MaxPoints { get; set; }
        public List<ChallengeLeaderboardEntryDTO> Entries { get; set; } = new();
    }

    // One user's first completed attempt on the challenge.
    public class ChallengeLeaderboardEntryDTO
    {
        public int Rank { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public int Score { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int TimeUsedSeconds { get; set; }
    }
}
