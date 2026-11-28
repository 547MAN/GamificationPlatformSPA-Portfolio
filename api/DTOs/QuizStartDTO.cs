namespace GamificationPlatform.DTOs
{
    // A started or resumed attempt, with the questions but not the correct answers.
    public class QuizStartDTO
    {
        public int ChallengeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? TimeLimitMinutes { get; set; }
        public int ChallengeAttemptId { get; set; }
        public DateTime StartedAt { get; set; }
        public List<QuizQuestionDTO> Questions { get; set; } = new();
    }

    // A question as shown while taking the quiz.
    public class QuizQuestionDTO
    {
        public int QuestionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string QuestionType { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int Points { get; set; }
        public List<QuizOptionDTO> Options { get; set; } = new();
    }

    // An answer option without the information about whether it is correct.
    public class QuizOptionDTO
    {
        public int QuestionOptionId { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}
