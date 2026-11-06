// Daniel Endara Guarderas
// Prameswara Wardhana

using SurveySays.Models.Categorization;
using SurveySays.Models.DbModels;

namespace SurveySays.Services
{
    /// <summary>
    /// Treats the AI's answer as untrusted and turns it into a clean
    /// proposal. Response IDs the AI invented are dropped, a response is
    /// placed in at most one category, names are trimmed and length-checked,
    /// and names that match an existing category (ignoring case) reuse that
    /// category instead of creating a duplicate.
    /// </summary>
    public static class CategorizationProposalBuilder
    {
        private const int MaxCategoryNameLength = 100;

        public static CategorizationProposal Build(
            AiCategorizationResult ai,
            int questionId,
            string adminId,
            IReadOnlyDictionary<int, string> sentResponses,
            IReadOnlyList<CanonicalCategory> existingCategories)
        {
            var proposal = new CategorizationProposal
            {
                ProposalId = Guid.NewGuid().ToString("N"),
                QuestionId = questionId,
                AdminId = adminId,
                CreatedAtUtc = DateTime.UtcNow,
            };

            var existingByName = existingCategories.ToDictionary(
                c => c.Name, StringComparer.OrdinalIgnoreCase);

            var proposedByName = new Dictionary<string, ProposedCategory>(
                StringComparer.OrdinalIgnoreCase);

            var assigned = new HashSet<int>();
            int unknownIds = 0;
            int duplicateIds = 0;
            int badNames = 0;

            foreach (AiCategory aiCategory in ai.Categories)
            {
                string name = (aiCategory.Name ?? string.Empty).Trim();

                if (name.Length == 0 || name.Length > MaxCategoryNameLength)
                {
                    badNames++;
                    continue;
                }

                if (!proposedByName.TryGetValue(name, out ProposedCategory? proposed))
                {
                    proposed = new ProposedCategory { Name = name };

                    if (existingByName.TryGetValue(name, out CanonicalCategory? existing))
                    {
                        // Use the spelling already stored in the database.
                        proposed.Name = existing.Name;
                        proposed.ExistingCategoryId = existing.Id;
                    }

                    proposedByName[name] = proposed;
                }

                foreach (int responseId in aiCategory.ResponseIds)
                {
                    // Only IDs we actually sent are acceptable.
                    if (!sentResponses.TryGetValue(responseId, out string? text))
                    {
                        unknownIds++;
                        continue;
                    }

                    // A response may be placed in only one category.
                    if (!assigned.Add(responseId))
                    {
                        duplicateIds++;
                        continue;
                    }

                    proposed.Responses.Add(new ProposedResponse
                    {
                        ResponseId = responseId,
                        AnswerText = text,
                    });
                }
            }

            proposal.Categories = proposedByName.Values
                .Where(c => c.Responses.Count > 0)
                .OrderByDescending(c => c.IsExisting)
                .ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (unknownIds > 0)
            {
                proposal.Warnings.Add(
                    $"{unknownIds} response ID(s) returned by the AI were not in the request and were ignored.");
            }

            if (duplicateIds > 0)
            {
                proposal.Warnings.Add(
                    $"{duplicateIds} response(s) were placed in more than one category; only the first placement was kept.");
            }

            if (badNames > 0)
            {
                proposal.Warnings.Add(
                    $"{badNames} category name(s) were empty or too long and were ignored.");
            }

            int left = sentResponses.Count - assigned.Count;
            if (left > 0)
            {
                proposal.Warnings.Add(
                    $"{left} response(s) were not categorized by the AI and stay uncategorized.");
            }

            return proposal;
        }
    }
}
