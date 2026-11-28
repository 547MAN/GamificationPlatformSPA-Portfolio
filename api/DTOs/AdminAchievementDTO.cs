namespace GamificationPlatform.DTOs
{
    // An achievement as shown and edited in Achievement Management.
    public class AdminAchievementDTO
    {
        public int AchievementId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Points { get; set; }
        public string Type { get; set; } = string.Empty;
        public int RequirementValue { get; set; }
        public bool IsActive { get; set; }
        public bool IsGoal { get; set; }
    }
}
