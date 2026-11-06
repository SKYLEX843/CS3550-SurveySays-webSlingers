// Daniel Endara Guarderas
// Prameswara Wardhana

namespace SurveySays.Services
{
    /// <summary>One response sent to the AI: its database ID and its text.</summary>
    public record AiResponseItem(int Id, string Text);

    /// <summary>Everything the AI needs to group responses to one question.</summary>
    public record AiCategorizationRequest(
        string Question,
        IReadOnlyList<string> ExistingCategories,
        IReadOnlyList<AiResponseItem> Responses,
        string? AdminInstructions);

    /// <summary>One category proposed by the AI and the response IDs it chose for it.</summary>
    public record AiCategory(string Name, List<int> ResponseIds);

    /// <summary>
    /// The outcome of one AI call. When Success is false, ErrorMessage is a
    /// message that is safe to show to the administrator.
    /// </summary>
    public record AiCategorizationResult(
        bool Success,
        string? ErrorMessage,
        IReadOnlyList<AiCategory> Categories)
    {
        public static AiCategorizationResult Failure(string message) =>
            new(false, message, Array.Empty<AiCategory>());
    }

    /// <summary>
    /// Sends survey responses to a remote AI service and returns its
    /// proposed categories. Nothing it returns is trusted yet; the caller
    /// must validate it before use.
    /// </summary>
    public interface IAiCategorizationService
    {
        Task<AiCategorizationResult> CategorizeAsync(
            AiCategorizationRequest request,
            CancellationToken cancellationToken = default);
    }
}
