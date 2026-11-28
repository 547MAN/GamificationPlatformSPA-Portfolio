namespace GamificationPlatform.DTOs
{
    // The current user's completed attempts on one challenge, shown on Challenge Details.
    public class ChallengeAttemptsDTO
    {
        public int ChallengeId { get; set; }
        public int MaxPoints { get; set; }
        public List<ChallengeAttemptDTO> Attempts { get; set; } = new();
    }

    // One completed attempt in the challenge history.
    public class ChallengeAttemptDTO
    {
        public int ChallengeAttemptId { get; set; }
        public int AttemptNumber { get; set; }
        public int Score { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int TimeUsedSeconds { get; set; }
        public bool IsBest { get; set; }
        public bool IsLatest { get; set; }
    }
}
