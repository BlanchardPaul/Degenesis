namespace Domain.Characters;
public class Potential : Domain.Users.IGmOwnedRule
{
    public Guid Id { get; set; }
    public Guid? IdGm { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool CharacterMustBePrimal { get; set; }
    public bool CharacterMustBeFocus { get; set; }
    public Guid? CultId { get; set; }
    public Cult? Cult { get; set; } = new();
    public List<PotentialPrerequisite> Prerequisites { get; set; } = [];

}