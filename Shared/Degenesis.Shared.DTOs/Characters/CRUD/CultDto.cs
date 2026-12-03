namespace Degenesis.Shared.DTOs.Characters.CRUD;

public class CultDto : CultCreateDto
{
    public Guid Id { get; set; }
    public string? LogoName { get; set; }
}

public class CultCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageName { get; set; }
    public List<SkillDto> BonusSkills { get; set; } = [];
}
