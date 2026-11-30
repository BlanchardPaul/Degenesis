namespace Domain.Characters;
public class Skill : Domain.Users.IGmOwnedRule
{
    public Guid Id { get; set; }
    public Guid? IdGm { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public Guid CAttributeId { get; set; }
    public bool IsFocusOriented { get; set; }
    public CAttribute CAttribute { get; set; } = null!;
}