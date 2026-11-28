namespace GamificationPlatform.DTOs
{
    // The result returned when an attempt is submitted or exited.
    public class QuizResultDTO
    {
        public int ChallengeId { get; set; }
        public string ChallengeTitle { get; set; } = string.Empty;
        public int ChallengeAttemptId { get; set; }
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int TimeUsedSeconds { get; set; }
        public bool ShowAnswers { get; set; }
        public bool Exited { get; set; }
        public bool TimedOut { get; set; }
        public string AttemptDetailsUrl { get; set; } = string.Empty;
    }
}
