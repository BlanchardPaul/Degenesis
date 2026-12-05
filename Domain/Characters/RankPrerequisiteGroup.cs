namespace Domain.Characters;

public class RankPrerequisiteGroup : Domain.Users.IGmOwnedRule
{
    public Guid Id { get; set; }
    public Guid? IdGm { get; set; }
    public Guid RankId { get; set; }
    public Rank Rank { get; set; } = null!;
    public int Order { get; set; }
    public List<RankPrerequisite> Conditions { get; set; } = [];
}
