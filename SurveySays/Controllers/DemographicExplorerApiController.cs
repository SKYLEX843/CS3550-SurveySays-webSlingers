// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;
using SurveySays.Models.DbModels;
using SurveySays.Models.ViewModels;
using SurveySays.Services;

namespace SurveySays.Controllers
{
    /// <summary>
    /// Provides read-only, administrator-only JSON endpoints for
    /// the Demographic Insights dashboard. The endpoints return
    /// aggregate information instead of individual user records.
    /// </summary>
    [ApiController]
    [Authorize(Roles = RoleNames.Admin)]
    [Route("api/v1/demographic-explorer")]
    public class DemographicExplorerApiController : ControllerBase
    {
        // NEW (A10): the threshold now lives in PrivacyRules so the Feud
        // game uses the same value. This alias keeps the code below unchanged.
        private const int MinimumGroupSize = PrivacyRules.MinimumGroupSize;
        private readonly ApplicationDbContext db;

        /// <summary>
        /// Initializes the demographic explorer API controller.
        /// </summary>
        /// <param name="db">The application's database context.</param>
        public DemographicExplorerApiController(ApplicationDbContext db)
        {
            this.db = db;
        }

        /// <summary>
        /// Returns approved survey questions that have at least
        /// one categorized response.
        /// </summary>
        /// <returns>
        /// A JSON list containing question identifiers and prompts.
        /// </returns>
        [HttpGet("questions")]
        public async Task<IActionResult> GetQuestions()
        {
            var questions = await db.Questions
                .AsNoTracking()
                .Where(q => q.Status == QuestionStatus.Approved)
                .Where(q => db.ResponseCategoryAssignments
                    .Any(a => a.Response!.QuestionId == q.Id))
                .OrderBy(q => q.Id)
                .Select(q => new
                {
                    id = q.Id,
                    prompt = q.Prompt
                })
                .ToListAsync();

            return Ok(questions);
        }

        /// <summary>
        /// Returns aggregate demographic counts for the selected
        /// grouping, country, age range, and education level.
        /// Groups containing fewer than five users are suppressed
        /// to prevent disclosure of individual information.
        /// </summary>
        /// <param name="grouping">
        /// The demographic grouping: country, age, or education.
        /// </param>
        /// <param name="country">Optional country filter.</param>
        /// <param name="ageRange">Optional age range filter.</param>
        /// <param name="educationLevel">Optional education level filter.</param>
        /// <returns>
        /// Chart-ready JSON containing group labels and counts,
        /// or an appropriate empty, error, or privacy response.
        /// </returns>
        [HttpGet("demographics")]
        public async Task<IActionResult> GetDemographics(
            string grouping = "country",
            string? country = null,
            string? ageRange = null,
            EducationLevel? educationLevel = null)
        {
            // Validate the requested demographic grouping.
            if (grouping != "country" &&
                grouping != "age" &&
                grouping != "education")
            {
                return BadRequest(new
                {
                    message = "Invalid demographic grouping."
                });
            }

            // Validate the requested age range.
            if (!string.IsNullOrEmpty(ageRange) &&
                ageRange != "Under 18" &&
                ageRange != "18-24" &&
                ageRange != "25-34" &&
                ageRange != "35-44" &&
                ageRange != "45-54" &&
                ageRange != "55+")
            {
                return BadRequest(new
                {
                    message = "Invalid age range."
                });
            }

            // Validate the requested education level.
            if (educationLevel.HasValue &&
                !Enum.IsDefined(educationLevel.Value))
            {
                return BadRequest(new
                {
                    message = "Invalid education level."
                });
            }

            // Retrieve only the demographic fields needed
            // for aggregate calculations.
            var demographics = await db.Demographics
                .AsNoTracking()
                .Select(d => new
                {
                    d.Country,
                    d.BirthYear,
                    d.EducationLevel
                })
                .ToListAsync();

            int currentYear = DateTime.UtcNow.Year;

            // Apply the selected country filter.
            if (!string.IsNullOrWhiteSpace(country))
            {
                demographics = demographics
                    .Where(d => d.Country == country)
                    .ToList();
            }

            // Apply the selected age filter.
            if (!string.IsNullOrEmpty(ageRange))
            {
                demographics = demographics
                    .Where(d =>
                    {
                        int age = currentYear - d.BirthYear;

                        if (ageRange == "Under 18")
                            return age < 18;

                        if (ageRange == "18-24")
                            return age >= 18 && age <= 24;

                        if (ageRange == "25-34")
                            return age >= 25 && age <= 34;

                        if (ageRange == "35-44")
                            return age >= 35 && age <= 44;

                        if (ageRange == "45-54")
                            return age >= 45 && age <= 54;

                        return age >= 55;
                    })
                    .ToList();
            }

            // Apply the selected education level filter.
            if (educationLevel.HasValue)
            {
                demographics = demographics
                    .Where(d => d.EducationLevel == educationLevel.Value)
                    .ToList();
            }

            // Do not reveal counts for populations
            // containing fewer than five users.


            if (demographics.Count == 0)
            {
                return Ok(new
                {
                    suppressed = false,
                    message = "No demographic data is available.",
                    labels = Array.Empty<string>(),
                    counts = Array.Empty<int>()
                });
            }

            if (demographics.Count < MinimumGroupSize)
            {
                return Ok(new
                {
                    suppressed = true,
                    message = "Not enough users to display these results.",
                    labels = Array.Empty<string>(),
                    counts = Array.Empty<int>()
                });
            }

            // Convert demographics into labeled groups.
            var grouped = demographics
                .Select(d => new
                {
                    label = grouping == "country"
                        ? d.Country
                        : grouping == "education"
                            ? d.EducationLevel.ToString()
                            : currentYear - d.BirthYear < 18
                                ? "Under 18"
                                : currentYear - d.BirthYear <= 24
                                    ? "18-24"
                                    : currentYear - d.BirthYear <= 34
                                        ? "25-34"
                                        : currentYear - d.BirthYear <= 44
                                            ? "35-44"
                                            : currentYear - d.BirthYear <= 54
                                                ? "45-54"
                                                : "55+"
                })
                .GroupBy(d => d.label)
                .Select(g => new
                {
                    label = g.Key,
                    count = g.Count()
                })
                // Suppress individual categories smaller than five.
                .Where(g => g.count >= MinimumGroupSize)
                .OrderBy(g => g.label)
                .ToList();

            return Ok(new
            {
                suppressed = grouped.Count == 0,
                message = grouped.Count == 0
                    ? "No demographic groups meet the privacy threshold."
                    : "",
                labels = grouped.Select(g => g.label).ToArray(),
                counts = grouped.Select(g => g.count).ToArray()
            });
        }

        /// <summary>
        /// Returns categorized survey-answer counts for an approved question
        /// and the selected demographic population. Small populations and
        /// categories are suppressed to protect individual user privacy.
        /// </summary>
        /// <param name="questionId">
        /// The approved survey question identifier.
        /// </param>
        /// <param name="country">Optional country filter.</param>
        /// <param name="ageRange">Optional age range filter.</param>
        /// <param name="educationLevel">Optional education level filter.</param>
        /// <returns>
        /// Chart-ready JSON containing category labels and response counts,
        /// or an error, empty-result, or privacy-suppression message.
        /// </returns>
        [HttpGet("question-answers")]
        public async Task<IActionResult> GetQuestionAnswers(
            int questionId,
            string? country = null,
            string? ageRange = null,
            EducationLevel? educationLevel = null)
        {
            // Verify that the requested question is approved.
            bool questionExists = await db.Questions
                .AsNoTracking()
                .AnyAsync(q =>
                    q.Id == questionId &&
                    q.Status == QuestionStatus.Approved);

            if (!questionExists)
            {
                return NotFound(new
                {
                    message = "The selected question is unavailable."
                });
            }

            // Reject unsupported age filters.
            if (!string.IsNullOrEmpty(ageRange) &&
                ageRange != "Under 18" &&
                ageRange != "18-24" &&
                ageRange != "25-34" &&
                ageRange != "35-44" &&
                ageRange != "45-54" &&
                ageRange != "55+")
            {
                return BadRequest(new
                {
                    message = "Invalid age range."
                });
            }

            // Validate the requested education level.
            if (educationLevel.HasValue &&
                !Enum.IsDefined(educationLevel.Value))
            {
                return BadRequest(new
                {
                    message = "Invalid education level."
                });
            }

            int currentYear = DateTime.UtcNow.Year;

            // Find users belonging to the selected population.
            // User identifiers remain on the server.
            var demographics = await db.Demographics
                .AsNoTracking()
                .Select(d => new
                {
                    d.UserId,
                    d.Country,
                    d.BirthYear,
                    d.EducationLevel
                })
                .ToListAsync();

            // Apply the country filter.
            if (!string.IsNullOrWhiteSpace(country))
            {
                demographics = demographics
                    .Where(d => d.Country == country)
                    .ToList();
            }

            // Apply the age filter.
            if (!string.IsNullOrEmpty(ageRange))
            {
                demographics = demographics
                    .Where(d =>
                    {
                        int age = currentYear - d.BirthYear;

                        if (ageRange == "Under 18")
                            return age < 18;

                        if (ageRange == "18-24")
                            return age >= 18 && age <= 24;

                        if (ageRange == "25-34")
                            return age >= 25 && age <= 34;

                        if (ageRange == "35-44")
                            return age >= 35 && age <= 44;

                        if (ageRange == "45-54")
                            return age >= 45 && age <= 54;

                        return age >= 55;
                    })
                    .ToList();
            }

            // Apply the selected education level filter.
            if (educationLevel.HasValue)
            {
                demographics = demographics
                    .Where(d => d.EducationLevel == educationLevel.Value)
                    .ToList();
            }

            // Never return results for populations smaller than five.
            if (demographics.Count == 0)
            {
                return Ok(new
                {
                    suppressed = false,
                    message = "No demographic data is available.",
                    labels = Array.Empty<string>(),
                    counts = Array.Empty<int>()
                });
            }

            if (demographics.Count < MinimumGroupSize)
            {
                return Ok(new
                {
                    suppressed = true,
                    message = "Not enough users to display these results.",
                    labels = Array.Empty<string>(),
                    counts = Array.Empty<int>()
                });
            }

            // Select only users in the filtered population.
            var userIds = demographics
                .Select(d => d.UserId)
                .ToList();

            // Count approved category assignments for the question.
            var categories = await db.ResponseCategoryAssignments
                .AsNoTracking()
                .Where(a =>
                    a.Response != null &&
                    a.Response.QuestionId == questionId &&
                    userIds.Contains(a.Response.UserId))
                .GroupBy(a => a.CanonicalCategory!.Name)
                .Select(g => new
                {
                    label = g.Key,
                    count = g.Count()
                })
                .OrderBy(g => g.label)
                .ToListAsync();

            // No approved category assignments were found.
            if (categories.Count == 0)
            {
                return Ok(new
                {
                    suppressed = false,
                    message = "No categorized responses are available.",
                    labels = Array.Empty<string>(),
                    counts = Array.Empty<int>()
                });
            }

            // Suppress categories representing fewer than five users.
            var visibleCategories = categories
                .Where(c => c.count >= MinimumGroupSize)
                .ToList();

            if (visibleCategories.Count == 0)
            {
                return Ok(new
                {
                    suppressed = true,
                    message = "Not enough categorized responses to display.",
                    labels = Array.Empty<string>(),
                    counts = Array.Empty<int>()
                });
            }

            return Ok(new
            {
                suppressed = false,
                message = "",
                labels = visibleCategories.Select(c => c.label).ToArray(),
                counts = visibleCategories.Select(c => c.count).ToArray()
            });
        }
    }
}
