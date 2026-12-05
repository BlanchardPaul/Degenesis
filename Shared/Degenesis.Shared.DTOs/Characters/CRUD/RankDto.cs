namespace Degenesis.Shared.DTOs.Characters.CRUD;

public class RankCreateDto
{
    public Guid CultId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Equipment { get; set; } = string.Empty;
    public List<Guid> ParentRankIds { get; set; } = [];
    public List<RankPrerequisiteGroupDto> PrerequisiteGroups { get; set; } = [];
}

public class RankDto : RankCreateDto
{
    public Guid Id { get; set; }
    public CultDto Cult { get; set; } = new();
    public List<RankDto> ParentRanks { get; set; } = [];
}

public class RankPrerequisiteGroupDto
{
    public int Order { get; set; }
    public List<RankPrerequisiteDto> Conditions { get; set; } = [];
}
