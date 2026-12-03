namespace Domain.Characters;

public class Cult : Domain.Users.IGmOwnedRule
{
    public Guid Id { get; set; }
    public Guid? IdGm { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageName { get; set; }
    public string? LogoName { get; set; }

    // Skills wich can get a +1
    public List<Skill> BonusSkills { get; set; } = [];
}