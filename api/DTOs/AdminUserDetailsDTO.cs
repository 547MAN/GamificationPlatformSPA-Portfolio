namespace GamificationPlatform.DTOs
{
    // A user's details page for administrators.
    public class AdminUserDetailsDTO
    {
        public AdminUserInfoDTO User { get; set; } = new();
        public List<CreatedChallengeDTO> CreatedChallenges { get; set; } = new();
        public List<UserChallengeHistoryDTO> ChallengeHistory { get; set; } = new();
    }

    // The account details shown at the top of the page.
    public class AdminUserInfoDTO
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }

    // A challenge the user has created.
    public class CreatedChallengeDTO
    {
        public int ChallengeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
        public bool IsCore { get; set; }
        public int Questions { get; set; }
        public int MaxPoints { get; set; }
    }

    // The user's completed attempts on one challenge.
    public class UserChallengeHistoryDTO
    {
        public int ChallengeId { get; set; }
        public string ChallengeTitle { get; set; } = string.Empty;
        public int MaxPoints { get; set; }
        public List<UserAttemptHistoryDTO> Attempts { get; set; } = new();
    }

    // One completed attempt in the user's history.
    public class UserAttemptHistoryDTO
    {
        public int ChallengeAttemptId { get; set; }
        public int AttemptNumber { get; set; }
        public int Score { get; set; }
        public string? TimeUsed { get; set; }
        public string? CompletedAt { get; set; }
        public bool IsBest { get; set; }
        public bool IsLatest { get; set; }
    }
}
