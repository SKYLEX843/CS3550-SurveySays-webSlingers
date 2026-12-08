// Daniel Endara Guarderas
// Prameswara Wardhana

namespace SurveySays.Services
{
    /// <summary>
    /// NEW (A10): privacy rules shared by every feature that shows
    /// aggregate survey data. Keeping the threshold in one place means the
    /// Demographic Insights API (A9) and the Feud game (A10) can never
    /// disagree about it.
    /// </summary>
    public static class PrivacyRules
    {
        /// <summary>
        /// The smallest group that may be shown. A population, demographic
        /// group, or answer category with fewer members than this is
        /// suppressed so very small groups are not exposed.
        /// </summary>
        public const int MinimumGroupSize = 5;
    }
}
