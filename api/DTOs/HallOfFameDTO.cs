namespace GamificationPlatform.DTOs
{
    // The public Hall of Fame ranking.
    public class HallOfFameDTO
    {
        public List<HallOfFameEntryDTO> Users { get; set; } = new();
    }

    // One ranked user in the Hall of Fame.
    public class HallOfFameEntryDTO
    {
        public int Rank { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string MilestoneName { get; set; } = string.Empty;
        public string MilestoneIcon { get; set; } = string.Empty;
        public int AchievementCount { get; set; }
        public int AchievementPoints { get; set; }
    }
}
