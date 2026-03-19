namespace MapMods;

public enum ModRating
{
    Good,
    Neutral,
    Bad,
    Critical
}

public class ModClassification
{
    public string ModId { get; set; }       // ID interno do mod (ex: "MapMonsterLife")
    public string DisplayText { get; set; } // Texto que aparece no item (ex: "Monsters have 30% more Life")
    public ModRating Rating { get; set; } = ModRating.Neutral;
}
