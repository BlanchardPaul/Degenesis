namespace Domain.Characters;

public class Culture : Domain.Users.IGmOwnedRule
{
    public Guid Id { get; set; }
    public Guid? IdGm { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? LogoName { get; set; }

    public string Description { get; set; } = string.Empty;

    // Available Cults in the Culture
    public List<Cult> AvailableCults { get; set; } = [];

    // Attributes wich can get a +1
    public List<CAttribute> BonusAttributes { get; set; } = [];

    // Skills wich can get a +1
    public List<Skill> BonusSkills { get; set; } = [];
}