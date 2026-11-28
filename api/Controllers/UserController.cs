
using GamificationPlatform.DAL;
using GamificationPlatform.DTOs;
using GamificationPlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GamificationPlatform.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<UsersController> _logger;

        public UsersController(
            IUserRepository userRepository,
            UserManager<User> userManager,
            ILogger<UsersController> logger)
        {
            _userRepository = userRepository;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userRepository.GetAllUsersAsync();
            var result = new List<AdminUserDTO>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                result.Add(new AdminUserDTO
                {
                    UserId = user.Id,
                    Username = user.UserName,
                    Email = user.Email,
                    Roles = roles,
                    ChallengesCreated = user.CreatedChallenges.Count
                });
            }

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUserDetails(int id)
        {
            var user = await _userRepository.GetUserWithDetailsAsync(id);

            if (user == null)
            {
                _logger.LogWarning(
                    "User details requested for user {UserId}, but the user was not found.",
                    id);

                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);

            var createdChallenges = user.CreatedChallenges
                .Select(challenge => new CreatedChallengeDTO
                {
                    ChallengeId = challenge.ChallengeId,
                    Title = challenge.Title,
                    Description = challenge.Description,
                    ImageUrl = challenge.ImageUrl,
                    IsPublished = challenge.IsPublished,
                    IsCore = challenge.IsCore,
                    Questions = challenge.Questions.Count,
                    MaxPoints = challenge.Questions.Sum(
                        question => question.Points)
                })
                .ToList();

            var challengeHistory = user.UserChallenges
                .Select(userChallenge =>
                {
                    var attempts = userChallenge.Attempts
                        .Where(attempt => attempt.Completed)
                        .OrderByDescending(attempt => attempt.CompletedAt)
                        .ToList();

                    if (attempts.Count == 0)
                        return (UserChallengeHistoryDTO?)null;

                    var chronological = attempts
                        .OrderBy(attempt => attempt.CompletedAt)
                        .ThenBy(attempt => attempt.ChallengeAttemptId)
                        .ToList();

                    var latest = attempts.First();

                    var best = attempts
                        .OrderByDescending(attempt => attempt.Score)
                        .ThenBy(attempt =>
                            (attempt.CompletedAt ?? attempt.StartedAt)
                            - attempt.StartedAt)
                        .First();

                    return new UserChallengeHistoryDTO
                    {
                        ChallengeId = userChallenge.Challenge.ChallengeId,
                        ChallengeTitle = userChallenge.Challenge.Title,
                        MaxPoints = userChallenge.Challenge.Questions.Sum(
                            question => question.Points),

                        Attempts = attempts.Select(attempt =>
                        {
                            var duration =
                                attempt.CompletedAt - attempt.StartedAt;

                            string? timeUsed = duration.HasValue
                                ? duration.Value.TotalMinutes >= 1
                                    ? $"{Math.Round(duration.Value.TotalMinutes)} min"
                                    : $"{Math.Round(duration.Value.TotalSeconds)} sec"
                                : null;

                            return new UserAttemptHistoryDTO
                            {
                                ChallengeAttemptId = attempt.ChallengeAttemptId,

                                AttemptNumber = chronological.FindIndex(
                                    item => item.ChallengeAttemptId ==
                                        attempt.ChallengeAttemptId) + 1,

                                Score = attempt.Score,
                                TimeUsed = timeUsed,

                                CompletedAt = attempt.CompletedAt?
                                    .ToString("dd.MM.yyyy HH:mm"),

                                IsBest = attempt.ChallengeAttemptId ==
                                    best.ChallengeAttemptId,

                                IsLatest = attempt.ChallengeAttemptId ==
                                    latest.ChallengeAttemptId
                            };
                        }).ToList()
                    };
                })
                .OfType<UserChallengeHistoryDTO>()
                .ToList();

            _logger.LogInformation(
                "Admin viewed details for user {UserId}.", id);

            return Ok(new AdminUserDetailsDTO
            {
                User = new AdminUserInfoDTO
                {
                    UserId = user.Id,
                    Username = user.UserName,
                    Email = user.Email,
                    Roles = roles
                },
                CreatedChallenges = createdChallenges,
                ChallengeHistory = challengeHistory
            });
        }
    }
}
