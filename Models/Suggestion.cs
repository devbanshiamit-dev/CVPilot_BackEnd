namespace CVPilotAPI.Models
{
    public class Suggestions
    {
        public int SuggestionId { get; set; }
        public int AnalysisId { get; set; }
        public string Suggestion { get; set; } = string.Empty;
    }
}
