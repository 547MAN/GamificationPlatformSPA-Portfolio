namespace GamificationPlatform.DTOs
{
    // One row in the admin users table.
    public class AdminUserDTO
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
        public int ChallengesCreated { get; set; }
    }
}
