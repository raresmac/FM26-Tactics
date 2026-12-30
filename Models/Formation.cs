namespace FM26_Tactics.Models
{
    public class Formation
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // e.g., "Back 4", "Back 3"
        public string Slug => Name.Replace("-", ""); // Used for URL routing
    }
}