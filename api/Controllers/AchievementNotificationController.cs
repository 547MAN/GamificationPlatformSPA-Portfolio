using System.Security.Claims;
using GamificationPlatform.DAL;
using GamificationPlatform.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GamificationPlatform.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/achievement-notifications")]
    public class AchievementNotificationController : ControllerBase
    {
        private readonly IAchievementRepository _achievementRepository;
        private readonly ILogger<AchievementNotificationController> _logger;

        public AchievementNotificationController(
            IAchievementRepository achievementRepository,
            ILogger<AchievementNotificationController> logger)
        {
            _achievementRepository = achievementRepository;
            _logger = logger;
        }

        [HttpGet("unseen")]
        public async Task<IActionResult> GetUnseen()
        {
            if (!TryGetCurrentUserId(out int userId))
            {
                _logger.LogWarning(
                    "Achievement notification request rejected because the user ID is missing.");

                return Unauthorized();
            }

            var notifications = await _achievementRepository
                .GetUnseenUserAchievementsAsync(userId);

            return Ok(notifications.Select(ua => new AchievementNotificationDTO
            {
                UserAchievementId = ua.UserAchievementId,
                AchievementId = ua.AchievementId,
                Name = ua.Achievement.Name,
                Description = ua.Achievement.Description,
                Points = ua.Achievement.Points,
                IsGoal = ua.Achievement.IsGoal,
                UnlockedAt = ua.UnlockedAt
            }));
        }

        [HttpPost("{userAchievementId:int}/mark-seen")]
        public async Task<IActionResult> MarkSeen(int userAchievementId)
        {
            if (!TryGetCurrentUserId(out int userId))
            {
                _logger.LogWarning(
                    "Achievement notification request rejected because the user ID is missing.");

                return Unauthorized();
            }

            var markedAsSeen = await _achievementRepository
                .MarkNotificationSeenAsync(userAchievementId, userId);

            if (!markedAsSeen)
            {
                _logger.LogWarning(
                    "Notification {UserAchievementId} could not be marked as seen for user {UserId}.",
                    userAchievementId,
                    userId);

                return NotFound();
            }

            return Ok();
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out userId);
        }
    }
}
