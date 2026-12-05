using AutoMapper;
using Degenesis.Shared.DTOs._Artifacts;
using Degenesis.Shared.DTOs.Burns;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Degenesis.Shared.DTOs.Characters.CRUD.Inventory;
using Degenesis.Shared.DTOs.Characters.Display;
using Degenesis.Shared.DTOs.Equipments;
using Degenesis.Shared.DTOs.NPCs;
using Degenesis.Shared.DTOs.Protections;
using Degenesis.Shared.DTOs.Rooms;
using Degenesis.Shared.DTOs.Users;
using Degenesis.Shared.DTOs.Vehicles;
using Degenesis.Shared.DTOs.Weapons;
using Domain._Artifacts;
using Domain.Burns;
using Domain.Characters;
using Domain.Characters.Inventory;
using Domain.Equipments;
using Domain.NPCs;
using Domain.Protections;
using Domain.Rooms;
using Domain.Users;
using Domain.Vehicles;
using Domain.Weapons;

namespace Business;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ArtifactCreateDto, Artifact>();
        CreateMap<Artifact, ArtifactDto>();
        CreateMap<ArtifactDto, Artifact>();

        CreateMap<AttributeCreateDto, CAttribute>()
            .ForMember(dest => dest.Skills, opt => opt.Ignore());
        CreateMap<AttributeDto, CAttribute>()
            .ForMember(dest => dest.Skills, opt => opt.Ignore());
        CreateMap<CAttribute, AttributeDto>();


        CreateMap<BackgroundCreateDto, Background>();
        CreateMap<BackgroundDto, Background>();
        CreateMap<Background, BackgroundDto>();

        CreateMap<BaseNPCAttribute, BaseNPCAttributeDto>()
            .ForMember(dest => dest.AttributeName, opt => opt.MapFrom(src => src.Attribute.Name));
        CreateMap<BaseNPCSkill, BaseNPCSkillDto>()
            .ForMember(dest => dest.SkillName, opt => opt.MapFrom(src => src.Skill.Name))
            .ForMember(dest => dest.AttributeId, opt => opt.MapFrom(src => src.Skill.CAttributeId));
        CreateMap<BaseNPC, BaseNPCDto>()
            .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src => src.BaseNPCAttributes))
            .ForMember(dest => dest.Skills, opt => opt.MapFrom(src => src.BaseNPCSkills));

        CreateMap<BaseNPCDto, BaseNPC>()
            .IncludeBase<BaseNPCCreateDto, BaseNPC>();
        CreateMap<BaseNPCCreateDto, BaseNPC>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.BaseNPCAttributes, opt => opt.Ignore())
            .ForMember(dest => dest.BaseNPCSkills, opt => opt.Ignore());
        CreateMap<BaseNPC, NPC>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.IdRoom, opt => opt.Ignore())
            .ForMember(dest => dest.Room, opt => opt.Ignore())
            .ForMember(dest => dest.NPCAttributes, opt => opt.Ignore())
            .ForMember(dest => dest.NPCSkills, opt => opt.Ignore());

        CreateMap<BurnCreateDto, Burn>();
        CreateMap<Burn, BurnDto>();
        CreateMap<BurnDto, Burn>();

        CreateMap<CharacterCreateDto, Character>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())// Generated in DB
            .ForMember(dest => dest.Cult, opt => opt.Ignore())
            .ForMember(dest => dest.Culture, opt => opt.Ignore())
            .ForMember(dest => dest.Concept, opt => opt.Ignore())
            .ForMember(dest => dest.Room, opt => opt.Ignore())
            .ForMember(dest => dest.ApplicationUser, opt => opt.Ignore())
            .ForMember(dest => dest.IdApplicationUser, opt => opt.Ignore()) // Handled in the service where it can be retrieved in the context
            .ForMember(dest => dest.CharacterAttributes, opt => opt.Ignore())
            .ForMember(dest => dest.CharacterSkills, opt => opt.Ignore())
            .ForMember(dest => dest.CharacterBackgrounds, opt => opt.Ignore())
            .ForMember(dest => dest.CharacterBurns, opt => opt.Ignore())
            .ForMember(dest => dest.CharacterPontentials, opt => opt.Ignore())
            .ForMember(dest => dest.CharacterProtections, opt => opt.Ignore())
            .ForMember(dest => dest.CharacterEquipments, opt => opt.Ignore())
            .ForMember(dest => dest.CharacterArtifacts, opt => opt.Ignore())
            .ForMember(dest => dest.CharacterVehicles, opt => opt.Ignore())
            .ForMember(dest => dest.CharacterWeapons, opt => opt.Ignore())
            .ForMember(dest => dest.Rank, opt => opt.Ignore())
            .ForMember(dest => dest.Cult, opt => opt.Ignore());

        CreateMap<Character, CharacterDto>()
            .ForMember(dest => dest.Cult, opt => opt.MapFrom(src => src.Cult))
            .ForMember(dest => dest.Culture, opt => opt.MapFrom(src => src.Culture))
            .ForMember(dest => dest.Concept, opt => opt.MapFrom(src => src.Concept))
            .ForMember(dest => dest.Room, opt => opt.MapFrom(src => src.Room))
            .ForMember(dest => dest.Rank, opt => opt.MapFrom(src => src.Rank))
            .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src => src.CharacterAttributes))
            .ForMember(dest => dest.Skills, opt => opt.MapFrom(src => src.CharacterSkills))
            .ForMember(dest => dest.Backgrounds, opt => opt.MapFrom(src => src.CharacterBackgrounds))
            .ForMember(dest => dest.Potentials, opt => opt.MapFrom(src => src.CharacterPontentials));

        CreateMap<Character, CharacterDisplayDto>()
            .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src => src.CharacterAttributes))
            .ForMember(dest => dest.Skills, opt => opt.MapFrom(src => src.CharacterSkills))
            .ForMember(dest => dest.Backgrounds, opt => opt.MapFrom(src => src.CharacterBackgrounds))
            .ForMember(dest => dest.Potentials, opt => opt.MapFrom(src => src.CharacterPontentials))
            .ForMember(dest => dest.Protections, opt => opt.MapFrom(src => src.CharacterProtections))
            .ForMember(dest => dest.Equipments, opt => opt.MapFrom(src => src.CharacterEquipments))
            .ForMember(dest => dest.Artifacts, opt => opt.MapFrom(src => src.CharacterArtifacts))
            .ForMember(dest => dest.Burns, opt => opt.MapFrom(src => src.CharacterBurns))
            .ForMember(dest => dest.Vehicles, opt => opt.MapFrom(src => src.CharacterVehicles))
            .ForMember(dest => dest.Weapons, opt => opt.MapFrom(src => src.CharacterWeapons))
            .ForMember(dest => dest.CharacterSavedDiceRolls, opt => opt.MapFrom(src => src.CharacterSavedDiceRolls));

        CreateMap<CharacterArtifactCreateDto, CharacterArtifact>()
             .ForMember(dest => dest.Character, opt => opt.Ignore())
             .ForMember(dest => dest.Artifact, opt => opt.Ignore());
        CreateMap<CharacterArtifactDto, CharacterArtifact>()
             .ForMember(dest => dest.Character, opt => opt.Ignore())
             .ForMember(dest => dest.Artifact, opt => opt.Ignore());
        CreateMap<CharacterArtifact, CharacterArtifactDto>()
            .ForMember(dest => dest.Artifact, opt => opt.MapFrom(ca => ca.Artifact));

        CreateMap<CharacterAttributeDto, CharacterAttribute>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Attribute, opt => opt.Ignore());
        CreateMap<CharacterAttribute, CharacterAttributeDto>();
        CreateMap<CharacterAttribute, CharacterAttributeDisplayDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Attribute.Name));

        CreateMap<CharacterBasicInfosEditDto, Character>();

        CreateMap<CharacterBurnCreateDto, CharacterBurn>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Burn, opt => opt.Ignore());
        CreateMap<CharacterBurnDto, CharacterBurn>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Burn, opt => opt.Ignore());
        CreateMap<CharacterBurn, CharacterBurnDto>()
            .ForMember(dest => dest.Burn, opt => opt.MapFrom(ca => ca.Burn));

        CreateMap<CharacterBackgroundDto, CharacterBackground>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Background, opt => opt.Ignore());
        CreateMap<CharacterBackground, CharacterBackgroundDto>();
        CreateMap<CharacterBackground, CharacterBackgroundDisplayDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Background.Name));

        CreateMap<CharacterEquipmentCreateDto, CharacterEquipment>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Equipment, opt => opt.Ignore());
        CreateMap<CharacterEquipmentDto, CharacterEquipment>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Equipment, opt => opt.Ignore());
        CreateMap<CharacterEquipment, CharacterEquipmentDto>()
            .ForMember(dest => dest.Equipment, opt => opt.MapFrom(src => src.Equipment));

        CreateMap<CharacterPotentialDto, CharacterPotential>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Potential, opt => opt.Ignore());
        CreateMap<CharacterPotential, CharacterPotentialDto>();
        CreateMap<CharacterPotential, CharacterPotentialDisplayDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Potential.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Potential.Description));

        CreateMap<CharacterProtectionCreateDto, CharacterProtection>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Protection, opt => opt.Ignore());
        CreateMap<CharacterProtectionDto, CharacterProtection>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Protection, opt => opt.Ignore());
        CreateMap<CharacterProtection, CharacterProtectionDto>()
            .ForMember(dest => dest.Protection, opt => opt.MapFrom(src => src.Protection));

        CreateMap<CharacterSavedDiceRollDto, CharacterSavedDiceRoll>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Attribute, opt => opt.Ignore())
            .ForMember(dest => dest.Skill, opt => opt.Ignore());

        CreateMap<CharacterSavedDiceRoll, CharacterSavedDiceRollDto>();

        CreateMap<CharacterSavedDiceRoll, CharacterSavedDiceRollDisplayDto>()
            .ForMember(dest => dest.AttributeName, opt => opt.MapFrom(src => src.Attribute.Name))
            .ForMember(dest => dest.SkillName, opt => opt.MapFrom(src => src.Skill.Name));

        CreateMap<CharacterSkillDto, CharacterSkill>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Skill, opt => opt.Ignore());
        CreateMap<CharacterSkill, CharacterSkillDto>();
        CreateMap<CharacterSkill, CharacterSkillDisplayDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Skill.Name))
            .ForMember(dest => dest.AttributeId, opt => opt.MapFrom(src => src.Skill.CAttributeId));

        CreateMap<CharacterVehicleCreateDto, CharacterVehicle>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Vehicle, opt => opt.Ignore());
        CreateMap<CharacterVehicleDto, CharacterVehicle>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Vehicle, opt => opt.Ignore());
        CreateMap<CharacterVehicle, CharacterVehicleDto>()
            .ForMember(dest => dest.Vehicle, opt => opt.MapFrom(src => src.Vehicle));

        CreateMap<CharacterWeaponCreateDto, CharacterWeapon>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Weapon, opt => opt.Ignore());
        CreateMap<CharacterWeaponDto, CharacterWeapon>()
            .ForMember(dest => dest.Character, opt => opt.Ignore())
            .ForMember(dest => dest.Weapon, opt => opt.Ignore());
        CreateMap<CharacterWeapon, CharacterWeaponDto>()
            .ForMember(dest => dest.Weapon, opt => opt.MapFrom(src => src.Weapon));

        CreateMap<ConceptCreateDto, Concept>()
            .ForMember(dest => dest.BonusAttribute, opt => opt.Ignore())
            .ForMember(dest => dest.BonusSkills, opt => opt.Ignore());
        CreateMap<ConceptDto, Concept>()
            .ForMember(dest => dest.BonusAttribute, opt => opt.Ignore())
            .ForMember(dest => dest.BonusSkills, opt => opt.Ignore());
        CreateMap<Concept, ConceptDto>()
                   .ForMember(dest => dest.BonusAttribute, opt => opt.MapFrom(src => src.BonusAttribute))
                   .ForMember(dest => dest.BonusSkills, opt => opt.MapFrom(src => src.BonusSkills));

        CreateMap<CultCreateDto, Cult>()
            .ForMember(dest => dest.BonusSkills, opt => opt.Ignore());
        CreateMap<CultDto, Cult>()
            .ForMember(dest => dest.BonusSkills, opt => opt.Ignore())
            .ForMember(dest => dest.LogoName, opt => opt.Ignore());
        CreateMap<Cult, CultDto>()
            .ForMember(dest => dest.BonusSkills, opt => opt.MapFrom(src => src.BonusSkills));

        CreateMap<CultureCreateDto, Culture>()
            .ForMember(dest => dest.AvailableCults, opt => opt.Ignore())
            .ForMember(dest => dest.BonusAttributes, opt => opt.Ignore())
            .ForMember(dest => dest.BonusSkills, opt => opt.Ignore());
        CreateMap<CultureDto, Culture>()
            .ForMember(dest => dest.LogoName, opt => opt.Ignore())
            .ForMember(dest => dest.AvailableCults, opt => opt.Ignore())
            .ForMember(dest => dest.BonusAttributes, opt => opt.Ignore())
            .ForMember(dest => dest.BonusSkills, opt => opt.Ignore());
        CreateMap<Culture, CultureDto>()
            .ForMember(dest => dest.AvailableCults, opt => opt.MapFrom(src => src.AvailableCults))
            .ForMember(dest => dest.BonusAttributes, opt => opt.MapFrom(src => src.BonusAttributes))
            .ForMember(dest => dest.BonusSkills, opt => opt.MapFrom(src => src.BonusSkills));

        CreateMap<EquipmentCreateDto, Equipment>()
            .ForMember(dest => dest.EquipmentType, opt => opt.Ignore())
            .ForMember(dest => dest.Cults, opt => opt.Ignore());
        CreateMap<EquipmentDto, Equipment>()
            .ForMember(dest => dest.EquipmentType, opt => opt.Ignore())
            .ForMember(dest => dest.Cults, opt => opt.Ignore());
        CreateMap<Equipment, EquipmentDto>()
            .ForMember(dest => dest.EquipmentType, opt => opt.MapFrom(src => src.EquipmentType))
            .ForMember(dest => dest.Cults, opt => opt.MapFrom(src => src.Cults));

        CreateMap<EquipmentTypeCreateDto, EquipmentType>();
        CreateMap<EquipmentTypeDto, EquipmentType>();
        CreateMap<EquipmentType, EquipmentTypeDto>();

        CreateMap<NPCAttribute, NPCAttributeDto>()
            .ForMember(dest => dest.AttributeName, opt => opt.MapFrom(src => src.Attribute.Name));
        CreateMap<NPCSkill, NPCSkillDto>()
            .ForMember(dest => dest.SkillName, opt => opt.MapFrom(src => src.Skill.Name))
            .ForMember(dest => dest.AttributeId, opt => opt.MapFrom(src => src.Skill.CAttributeId));

        CreateMap<NPC, NPCDto>()
            .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src => src.NPCAttributes))
            .ForMember(dest => dest.Skills, opt => opt.MapFrom(src => src.NPCSkills));

        CreateMap<NPCDto, NPC>()
            .ForMember(dest => dest.NPCAttributes, opt => opt.Ignore())
            .ForMember(dest => dest.NPCSkills, opt => opt.Ignore());

        CreateMap<PotentialCreateDto, Potential>()
            .ForMember(dest => dest.Prerequisites, opt => opt.Ignore())
            .ForMember(dest => dest.Cult, opt => opt.Ignore());

        CreateMap<PotentialDto, Potential>()
            .ForMember(dest => dest.Cult, opt => opt.Ignore())
            .ForMember(dest => dest.Prerequisites, opt => opt.Ignore());

        CreateMap<Potential, PotentialDto>()
            .ForMember(dest => dest.Prerequisites, opt => opt.MapFrom(src => src.Prerequisites))
            .ForMember(dest => dest.Cult, opt => opt.MapFrom(src => src.Cult));

        CreateMap<PotentialPrerequisiteCreateDto, PotentialPrerequisite>()
            .ForMember(dest => dest.AttributeRequired, opt => opt.Ignore())
            .ForMember(dest => dest.SkillRequired, opt => opt.Ignore())
            .ForMember(dest => dest.BackgroundRequired, opt => opt.Ignore())
            .ForMember(dest => dest.RankRequired, opt => opt.Ignore());

        CreateMap<PotentialPrerequisiteDto, PotentialPrerequisite>()
            .ForMember(dest => dest.AttributeRequired, opt => opt.Ignore())
            .ForMember(dest => dest.SkillRequired, opt => opt.Ignore())
            .ForMember(dest => dest.BackgroundRequired, opt => opt.Ignore())
            .ForMember(dest => dest.RankRequired, opt => opt.Ignore());

        CreateMap<PotentialPrerequisite, PotentialPrerequisiteDto>()
            .ForMember(dest => dest.AttributeRequired, opt => opt.MapFrom(src => src.AttributeRequired))
            .ForMember(dest => dest.SkillRequired, opt => opt.MapFrom(src => src.SkillRequired))
            .ForMember(dest => dest.BackgroundRequired, opt => opt.MapFrom(src => src.BackgroundRequired))
            .ForMember(dest => dest.RankRequired, opt => opt.MapFrom(src => src.RankRequired));

        CreateMap<ProtectionCreateDto, Protection>()
            .ForMember(dest => dest.Cults, opt => opt.Ignore());
        CreateMap<ProtectionDto, Protection>()
            .ForMember(dest => dest.Cults, opt => opt.Ignore());
        CreateMap<Protection, ProtectionDto>()
            .ForMember(dest => dest.Cults, opt => opt.MapFrom(src => src.Cults));

        CreateMap<RankCreateDto, Rank>()
            .ForMember(dest => dest.PrerequisiteGroups, opt => opt.Ignore())
            .ForMember(dest => dest.Cult, opt => opt.Ignore())
            .ForMember(dest => dest.ParentRanks, opt => opt.Ignore())
            .ForMember(dest => dest.ChildRanks, opt => opt.Ignore());

        CreateMap<RankDto, Rank>()
            .ForMember(dest => dest.Cult, opt => opt.Ignore())
            .ForMember(dest => dest.PrerequisiteGroups, opt => opt.Ignore())
            .ForMember(dest => dest.ParentRanks, opt => opt.Ignore())
            .ForMember(dest => dest.ChildRanks, opt => opt.Ignore());

        CreateMap<RankPrerequisiteGroup, RankPrerequisiteGroupDto>()
            .ForMember(dest => dest.Conditions, opt => opt.MapFrom(src => src.Conditions));

        CreateMap<Rank, RankDto>()
            .ForMember(dest => dest.PrerequisiteGroups, opt => opt.MapFrom(src => src.PrerequisiteGroups.OrderBy(group => group.Order)))
            .ForMember(dest => dest.Cult, opt => opt.MapFrom(src => src.Cult))
            .ForMember(dest => dest.ParentRanks, opt => opt.MapFrom(src => src.ParentRanks))
            .ForMember(dest => dest.ParentRankIds, opt => opt.MapFrom(src => src.ParentRanks.Select(parent => parent.Id).ToList()))
            .MaxDepth(2);

        CreateMap<RankPrerequisiteCreateDto, RankPrerequisite>()
            .ForMember(dest => dest.AttributeRequired, opt => opt.Ignore())
            .ForMember(dest => dest.SkillRequired, opt => opt.Ignore())
            .ForMember(dest => dest.BackgroundRequired, opt => opt.Ignore());

        CreateMap<RankPrerequisiteDto, RankPrerequisite>()
            .ForMember(dest => dest.AttributeRequired, opt => opt.Ignore())
            .ForMember(dest => dest.SkillRequired, opt => opt.Ignore())
            .ForMember(dest => dest.BackgroundRequired, opt => opt.Ignore());

        CreateMap<RankPrerequisite, RankPrerequisiteDto>()
            .ForMember(dest => dest.AttributeRequired, opt => opt.MapFrom(src => src.AttributeRequired))
            .ForMember(dest => dest.SkillRequired, opt => opt.MapFrom(src => src.SkillRequired))
            .ForMember(dest => dest.BackgroundRequired, opt => opt.MapFrom(src => src.BackgroundRequired));

        CreateMap<SkillCreateDto, Skill>()
            .ForMember(dest => dest.CAttribute, opt => opt.Ignore());
        CreateMap<SkillDto, Skill>()
            .ForMember(dest => dest.CAttribute, opt => opt.Ignore());
        CreateMap<Skill, SkillDto>()
            .ForMember(dest => dest.CAttribute, opt => opt.MapFrom(src => src.CAttribute))
            .MaxDepth(2);

        CreateMap<RoomCreateDto, Room>()
            .ForMember(dest => dest.UserRooms, opt => opt.Ignore());
        CreateMap<Room, RoomDto>();
        CreateMap<RoomDto, Room>()
            .ForMember(dest => dest.UserRooms, opt => opt.Ignore());

        CreateMap<VehicleCreateDto, Vehicle>()
            .ForMember(dest => dest.VehicleType, opt => opt.Ignore())
            .ForMember(dest => dest.Cult, opt => opt.Ignore());
        CreateMap<VehicleDto, Vehicle>()
            .ForMember(dest => dest.VehicleType, opt => opt.Ignore())
            .ForMember(dest => dest.Cult, opt => opt.Ignore());
        CreateMap<Vehicle, VehicleDto>()
            .ForMember(dest => dest.VehicleType, opt => opt.MapFrom(src => src.VehicleType))
            .ForMember(dest => dest.Cult, opt => opt.MapFrom(src => src.Cult));

        CreateMap<VehicleTypeCreateDto, VehicleType>();
        CreateMap<VehicleTypeDto, VehicleType>();
        CreateMap<VehicleType, VehicleTypeDto>();

        CreateMap<WeaponCreateDto, Weapon>()
            .ForMember(dest => dest.WeaponType, opt => opt.Ignore())
            .ForMember(dest => dest.Attribute, opt => opt.Ignore())
            .ForMember(dest => dest.Skill, opt => opt.Ignore())
            .ForMember(dest => dest.Cults, opt => opt.Ignore());
        CreateMap<WeaponDto, Weapon>()
            .ForMember(dest => dest.WeaponType, opt => opt.Ignore())
            .ForMember(dest => dest.Attribute, opt => opt.Ignore())
            .ForMember(dest => dest.Skill, opt => opt.Ignore())
            .ForMember(dest => dest.Cults, opt => opt.Ignore());
        CreateMap<Weapon, WeaponDto>()
            .ForMember(dest => dest.WeaponType, opt => opt.MapFrom(src => src.WeaponType))
            .ForMember(dest => dest.Attribute, opt => opt.MapFrom(src => src.Attribute))
            .ForMember(dest => dest.Skill, opt => opt.MapFrom(src => src.Skill))
            .ForMember(dest => dest.Cults, opt => opt.MapFrom(src => src.Cults));

        CreateMap<WeaponTypeCreateDto, WeaponType>();
        CreateMap<WeaponTypeDto, WeaponType>();
        CreateMap<WeaponType, WeaponTypeDto>();

        CreateMap<UserCreateDto, ApplicationUser>();
    }
}