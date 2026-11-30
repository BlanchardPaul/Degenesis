using Domain.Characters;

namespace Domain.Equipments;
public class Equipment : Domain.Users.IGmOwnedRule
{
    public Guid Id { get; set; }
    public Guid? IdGm { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Effect { get; set; } = string.Empty;
    public int Encumbrance { get; set; } = 0;
    public int TechLevel { get; set; } = 1;
    public int SlotsTaken { get; set; } = 0;
    public string Value { get; set; } = string.Empty;
    public string Resources { get; set; } = string.Empty;
    public Guid EquipmentTypeId { get; set; }
    public EquipmentType EquipmentType { get; set; } = new();
    public List<Cult> Cults { get; set; } = [];
}