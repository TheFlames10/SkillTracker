namespace SkillTracker
{
    public class Skill
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public int ConfidenceLevel { get; set; }

        // Constructor to initialize the skill
        public Skill(string name, string category, int confidenceLevel)
        {
            Name = name;
            Category = category;
            ConfidenceLevel = confidenceLevel;
        }
    }
}
