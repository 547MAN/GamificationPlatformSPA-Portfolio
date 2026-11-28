
using System.ComponentModel.DataAnnotations;

namespace GamificationPlatform.Validation
{
    // Only image paths in the default image folder or the upload folder are accepted.
    // The controllers also check that the image exists and that the user may use it.
    public sealed class AllowedImageAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            // No image is allowed.
            if (value == null ||
                value is string text && string.IsNullOrWhiteSpace(text))
            {
                return true;
            }

            if (value is not string image)
            {
                return false;
            }

            // Default images keep their file name, such as "Software architecture.png".
            // The file name cannot contain a slash, so the path stays in the folder.
            bool isDefaultImage =
                System.Text.RegularExpressions.Regex.IsMatch(
                    image,
                    @"^/images/[^/\\]+\.(jpg|jpeg|png|webp)$",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            // Uploaded images use a GUID filename.
            bool isUploadedImage =
                System.Text.RegularExpressions.Regex.IsMatch(
                    image,
                    @"^/uploads/images/[a-fA-F0-9]{32}\.(jpg|jpeg|png|webp)$",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            return isDefaultImage || isUploadedImage;
        }
    }
}
