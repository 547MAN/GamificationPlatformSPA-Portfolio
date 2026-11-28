namespace GamificationPlatform.DTOs
{
    // A completed attempt with its answers. Answer details are null when they are hidden.
    public class AttemptDetailsDTO
    {
        public int ChallengeAttemptId { get; set; }
        public int ChallengeId { get; set; }
        public string ChallengeTitle { get; set; } = string.Empty;
        public int Score { get; set; }
        public int MaxPoints { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int TimeUsedSeconds { get; set; }
        public bool ShowAnswers { get; set; }
        public List<AttemptAnswerDTO> Answers { get; set; } = new();
    }

    // The result for one question in an attempt.
    public class AttemptAnswerDTO
    {
        public int QuestionId { get; set; }
        public string QuestionTitle { get; set; } = string.Empty;
        public string? QuestionDescription { get; set; }
        public string QuestionType { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int Points { get; set; }
        public bool IsCorrect { get; set; }
        public int PointsEarned { get; set; }
        public string? Explanation { get; set; }
        public List<int>? SelectedOptionIds { get; set; }
        public string? TextAnswer { get; set; }
        public List<string>? CorrectAnswers { get; set; }
        public List<AttemptOptionDTO>? Options { get; set; }
    }

    // An answer option with whether it is correct and whether the user chose it.
    public class AttemptOptionDTO
    {
        public int QuestionOptionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public bool IsSelected { get; set; }
    }
}
