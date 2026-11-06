// Daniel Endara Guarderas
// Prameswara Wardhana

namespace SurveySays.Services
{
    /// <summary>
    /// Settings for the Groq AI service. ApiKey and Model come from User
    /// Secrets in development and from appsettings.Production.json on the
    /// server, never from source control. The other values have sensible
    /// defaults and can be overridden in the same "Groq" configuration section.
    /// </summary>
    public class GroqOptions
    {
        public const string SectionName = "Groq";

        public string ApiKey { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public string BaseUrl { get; set; } = "https://api.groq.com/openai/v1/";

        /// <summary>Upper limit on the length of the AI's answer (tokens).</summary>
        public int MaxCompletionTokens { get; set; } = 1500;

        /// <summary>Low values make the answers more consistent.</summary>
        public double Temperature { get; set; } = 0.2;

        /// <summary>
        /// Batching: the most uncategorized responses sent in one request,
        /// which keeps each request inside the free plan's token limits.
        /// </summary>
        public int MaxResponsesPerRequest { get; set; } = 40;

        public int TimeoutSeconds { get; set; } = 60;
    }
}
