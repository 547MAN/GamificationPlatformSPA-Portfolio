namespace GamificationPlatform.DTOs
{
    // One of the current user's completed attempts on a challenge.
    public class QuizAttemptHistoryDTO
    {
        public int ChallengeAttemptId { get; set; }
        public int AttemptNumber { get; set; }
        public int Score { get; set; }
        public int TimeUsedSeconds { get; set; }
        public string TimeUsed { get; set; } = string.Empty;
        public DateTime? CompletedAt { get; set; }
        public bool IsBest { get; set; }
        public bool IsLatest { get; set; }
    }

    // Whether the current user left an attempt without finishing it.
    public class UnfinishedAttemptDTO
    {
        public bool HasUnfinishedAttempt { get; set; }
    }
}
