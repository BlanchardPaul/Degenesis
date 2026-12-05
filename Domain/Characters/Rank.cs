namespace Domain.Characters;
public class Rank : Domain.Users.IGmOwnedRule
{
    public Guid Id { get; set; }
    public Guid? IdGm { get; set; }
    public Guid CultId { get; set; }
    public Cult Cult { get; set; } = new();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Equipment { get; set; } = string.Empty;

    public List<RankPrerequisiteGroup> PrerequisiteGroups { get; set; } = [];

    public List<Rank> ParentRanks { get; set; } = [];
    public List<Rank> ChildRanks { get; set; } = [];
}
