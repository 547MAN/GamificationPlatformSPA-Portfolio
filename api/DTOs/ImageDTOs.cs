namespace GamificationPlatform.DTOs
{
    // A bundled or admin-uploaded image that everyone can use.
    public class DefaultImageDTO
    {
        public int DefaultImageId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }

    // An image in the current user's own library.
    public class UserImageDTO
    {
        public int UserImageId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }

    // A user's image as listed in Image Management, with the uploader.
    public class AdminUserImageDTO
    {
        public int UserImageId { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }

    // Both image libraries for Image Management.
    public class AdminImagesDTO
    {
        public List<AdminUserImageDTO> UserImages { get; set; } = new();
        public List<DefaultImageDTO> DefaultImages { get; set; } = new();
    }

    // The address of a newly uploaded image.
    public class UploadedImageDTO
    {
        public string ImageUrl { get; set; } = string.Empty;
    }

    // What changes if an image is deleted: challenges get Question 1, questions block the deletion.
    public class ImageDeletionImpactDTO
    {
        public string ImageName { get; set; } = string.Empty;
        public List<ImpactChallengeDTO> Challenges { get; set; } = new();
        public List<ImpactQuestionDTO> Questions { get; set; } = new();
    }

    // A challenge that uses the image as its cover.
    public class ImpactChallengeDTO
    {
        public int ChallengeId { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    // A question that uses the image.
    public class ImpactQuestionDTO
    {
        public int QuestionId { get; set; }
        public int ChallengeId { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    // The deletion impact for a default image, and whether it is the protected fallback.
    public class DefaultImageDeletionImpactDTO
    {
        public bool ProtectedFallback { get; set; }
        public ImageDeletionImpactDTO Impact { get; set; } = new();
    }
}
