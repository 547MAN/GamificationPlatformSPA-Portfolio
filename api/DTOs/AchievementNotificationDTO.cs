namespace GamificationPlatform.DTOs
{
    // An unlocked achievement the user has not been notified about yet.
    public class AchievementNotificationDTO
    {
        public int UserAchievementId { get; set; }
        public int AchievementId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Points { get; set; }
        public bool IsGoal { get; set; }
        public DateTime UnlockedAt { get; set; }
    }
}
