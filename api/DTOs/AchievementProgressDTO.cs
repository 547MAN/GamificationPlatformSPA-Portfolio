namespace GamificationPlatform.DTOs
{
    // A user's achievement page: points, milestone and every active achievement.
    public class AchievementProgressDTO
    {
        public string Username { get; set; } = string.Empty;
        public int TotalPoints { get; set; }
        public int MaxPoints { get; set; }
        public int UnlockedCount { get; set; }
        public int TotalAchievements { get; set; }
        public string MilestoneName { get; set; } = string.Empty;
        public string MilestoneIcon { get; set; } = string.Empty;
        public string MilestoneMessage { get; set; } = string.Empty;
        public int CurrentMilestonePoints { get; set; }
        public int NextMilestonePoints { get; set; }
        public int ProgressPercent { get; set; }
        public List<AchievementStatusDTO> Achievements { get; set; } = new();
    }

    // One achievement and whether the user has unlocked it.
    public class AchievementStatusDTO
    {
        public int AchievementId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Points { get; set; }
        public bool IsGoal { get; set; }
        public bool IsUnlocked { get; set; }
        public DateTime? UnlockedAt { get; set; }
    }
}
