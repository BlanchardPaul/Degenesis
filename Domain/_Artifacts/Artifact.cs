namespace Domain._Artifacts;

public class Artifact : Domain.Users.IGmOwnedRule
{
    public Guid Id { get; set; } = new Guid();
    public Guid? IdGm { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}