using AutoMapper;
using Business.Hubs;
using DataAccessLayer;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Degenesis.Shared.DTOs.Characters.Display;
using Domain.Characters;
using Domain.Users;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;

namespace Business.Characters;
public interface ICharacterService
{
    Task<Result<CharacterDisplayDto>> GetCharacterByUserAndRoomAsync(Guid roomId, string userName);
    Task<Result<List<CharacterDisplayForGMListDto>>> GetAllCharactersInRoomAsync(Guid roomId, string userName);
    Task<Result<CharacterDisplayDto>> GetCharacterByIdForGMAsync(Guid characterId, string userName);
    Task<Result<object>> CreateCharacterAsync(CharacterCreateDto character, string userName);
    Task<Result<object>> UpdateCharacterBasicInfosAsync(CharacterBasicInfosEditDto characterBasicInfosEditDto, Guid roomId);
    Task<Result<object>> UpdateCharacterChroniclerMoneyAsync(IdIntEditDto characterChroniclerMoney, Guid roomId);
    Task<Result<object>> UpdateCharacterCurrentSporeInfestationAsync(IdIntEditDto characterCurrentSporeInfestation, Guid roomId);
    Task<Result<object>> UpdateCharacterEgoAsync(IdIntEditDto characterEgo, Guid roomId);
    Task<Result<object>> UpdateCharacterFleshWoundsAsync(IdIntEditDto characterFleshWounds, Guid roomId);
    Task<Result<object>> UpdateCharacterDinarAsync(IdIntEditDto characterDinar, Guid roomId);
    Task<Result<object>> UpdateCharacterNotesAsync(IdStringEditDto characterNotes, Guid roomId);
    Task<Result<object>> UpdateCharacterInventoryNotesAsync(IdStringEditDto characterInventoryNotes, Guid roomId);
    Task<Result<object>> UpdateCharacterPermanentSporeInfestationAsync(IdIntEditDto characterPermanentSporeInfestation, Guid roomId);
    Task<Result<object>> UpdateCharacterRankAsync(IdGuidEditDto characterRank, Guid roomId);
    Task<Result<object>> UpdateCharacterTraumaAsync(IdIntEditDto characterTrauma, Guid roomId);
    Task<Result<object>> UpdateCharacterXpAsync(IdIntEditDto characterXp, Guid roomId);
    Task<Result<object>> SetCharacterAvatarAsync(Guid characterId, Guid roomId, IFormFile file, string userName);
    Task<Result<object>> RemoveCharacterAvatarAsync(Guid characterId, Guid roomId, string userName);
    Task<Result<object>> DeleteCharacterAsync(Guid roomId, string userName);
}

public class CharacterService(ApplicationDbContext context, IMapper mapper, UserManager<ApplicationUser> userManager, IRoomBroadcastService broadcast, IWebHostEnvironment env) : ICharacterService
{
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IRoomBroadcastService _broadcast = broadcast;
    private readonly string _characterAvatarsFolder = Path.Combine(env.WebRootPath!, "character-avatars");

    private const int RequiredAvatarWidth = 512;
    private const int RequiredAvatarHeight = 512;
    private const long MaxAvatarSizeBytes = 2 * 1024 * 1024;
    private static readonly string[] AllowedAvatarExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public async Task<Result<CharacterDisplayDto>> GetCharacterByUserAndRoomAsync(Guid roomId, string userName)
    {
        try
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user is null)
                return new Result<CharacterDisplayDto> { IsError = true, Error = "User not found" };
            var character = await _context.Characters
                .AsSplitQuery()
                .Include(c => c.Cult)
                .Include(c => c.Culture)
                .Include(c => c.Concept)
                .Include(c => c.Room)
                .Include(c => c.Rank)
                .Include(c => c.CharacterAttributes)
                    .ThenInclude(ca => ca.Attribute)
                .Include(c => c.CharacterSkills)
                    .ThenInclude(cs => cs.Skill)
                .Include(c => c.CharacterBackgrounds)
                    .ThenInclude(cb => cb.Background)
                .Include(c => c.CharacterPontentials)
                    .ThenInclude(cp => cp.Potential)
                .Include(c => c.CharacterArtifacts)
                    .ThenInclude(ca => ca.Artifact)
                .Include(c => c.CharacterBurns)
                    .ThenInclude(cb => cb.Burn)
                .Include(c => c.CharacterEquipments)
                    .ThenInclude(ce => ce.Equipment)
                        .ThenInclude(e => e.EquipmentType)
                .Include(c => c.CharacterEquipments)
                    .ThenInclude(ce => ce.Equipment)
                        .ThenInclude(e => e.Cults)
                .Include(c => c.CharacterProtections)
                    .ThenInclude(cp => cp.Protection)
                        .ThenInclude(p => p.Cults)
                .Include(c => c.CharacterVehicles)
                    .ThenInclude(cv => cv.Vehicle)
                        .ThenInclude(v => v.VehicleType)
                .Include(c => c.CharacterVehicles)
                    .ThenInclude(cv => cv.Vehicle)
                        .ThenInclude(v => v.Cult)
                .Include(c => c.CharacterWeapons)
                    .ThenInclude(cw => cw.Weapon)
                        .ThenInclude(w => w.WeaponType)
                .Include(c => c.CharacterWeapons)
                    .ThenInclude(cw => cw.Weapon)
                        .ThenInclude(w => w.Cults)
                .Include(c => c.CharacterSavedDiceRolls)
                    .ThenInclude(csdr => csdr.Attribute)
                .Include(c => c.CharacterSavedDiceRolls)
                    .ThenInclude(csdr => csdr.Skill)
                .FirstOrDefaultAsync(c => c.IdRoom == roomId && c.IdApplicationUser == user.Id);
            if (character is null)
                return new Result<CharacterDisplayDto> { IsError = true, Error = "Character not found" };

            return new Result<CharacterDisplayDto> { Value = _mapper.Map<CharacterDisplayDto>(character) };
        }
        catch(Exception)
        {
            return new Result<CharacterDisplayDto> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<List<CharacterDisplayForGMListDto>>> GetAllCharactersInRoomAsync(Guid roomId, string userName)
    {
        try
        {
            List<CharacterDisplayForGMListDto> characterList = [];
            var user = await _userManager.FindByNameAsync(userName);
            if (user is null)
                return new Result<List<CharacterDisplayForGMListDto>> { IsError = true, Error = "User not found" };
            var userRoom = _context.UserRooms.FirstOrDefault(ur => ur.IdApplicationUser == user.Id && ur.IdRoom == roomId);
            if(userRoom is null)
                return new Result<List<CharacterDisplayForGMListDto>> { IsError = true, Error = "User Room not found" };
            if (!userRoom.IsGM)
                return new Result<List<CharacterDisplayForGMListDto>> { IsError = true, Error = "Complete characters list available for the GM only" };
            var characters = _context.Characters.Where(c => c.IdRoom == roomId).ToList();
            foreach (var character in characters)
            {
                var characterOwner = _context.Users.Find(character.IdApplicationUser);
                if (characterOwner is null)
                    return new Result<List<CharacterDisplayForGMListDto>> { IsError = true, Error = "A character's owner was not found" };
                characterList.Add(new CharacterDisplayForGMListDto
                {
                    Id = character.Id,
                    Name = character.Name,
                    PlayerName = characterOwner.UserName!,
                    AvatarName = character.AvatarName
                });
            }
            return new Result<List<CharacterDisplayForGMListDto>> { Value = characterList };
        }
        catch (Exception)
        {
            return new Result<List<CharacterDisplayForGMListDto>> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<CharacterDisplayDto>> GetCharacterByIdForGMAsync(Guid characterId, string userName)
    {
        try
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user is null)
                return new Result<CharacterDisplayDto> { IsError = true, Error = "User not found" };

            var character = await _context.Characters
                                        .AsSplitQuery()
                                        .Include(c => c.Cult)
                                        .Include(c => c.Culture)
                                        .Include(c => c.Concept)
                                        .Include(c => c.Room)
                                        .Include(c => c.Rank)
                                        .Include(c => c.CharacterAttributes)
                                            .ThenInclude(ca => ca.Attribute)
                                        .Include(c => c.CharacterSkills)
                                            .ThenInclude(cs => cs.Skill)
                                        .Include(c => c.CharacterBackgrounds)
                                            .ThenInclude(cb => cb.Background)
                                        .Include(c => c.CharacterPontentials)
                                            .ThenInclude(cp => cp.Potential)
                                        .Include(c => c.CharacterArtifacts)
                                            .ThenInclude(ca => ca.Artifact)
                                        .Include(c => c.CharacterBurns)
                                            .ThenInclude(cb => cb.Burn)
                                        .Include(c => c.CharacterEquipments)
                                            .ThenInclude(ce => ce.Equipment)
                                                .ThenInclude(e => e.EquipmentType)
                                        .Include(c => c.CharacterEquipments)
                                            .ThenInclude(ce => ce.Equipment)
                                                .ThenInclude(e => e.Cults)
                                        .Include(c => c.CharacterProtections)
                                            .ThenInclude(cp => cp.Protection)
                                                .ThenInclude(p => p.Cults)
                                        .Include(c => c.CharacterVehicles)
                                            .ThenInclude(cv => cv.Vehicle)
                                                .ThenInclude(v => v.VehicleType)
                                        .Include(c => c.CharacterVehicles)
                                            .ThenInclude(cv => cv.Vehicle)
                                                .ThenInclude(v => v.Cult)
                                        .Include(c => c.CharacterWeapons)
                                            .ThenInclude(cw => cw.Weapon)
                                                .ThenInclude(w => w.WeaponType)
                                        .Include(c => c.CharacterWeapons)
                                            .ThenInclude(cw => cw.Weapon)
                                                .ThenInclude(w => w.Cults)
                                        .FirstOrDefaultAsync(c => c.Id == characterId);

            if (character is null)
                return new Result<CharacterDisplayDto> { IsError = true, Error = "Character not found" };

            var userRoom = await _context.UserRooms
                .FirstOrDefaultAsync(ur => ur.IdApplicationUser == user.Id && ur.IdRoom == character.IdRoom);

            if (userRoom is null || (!userRoom.IsGM && character.IdApplicationUser != user.Id))
                return new Result<CharacterDisplayDto> { IsError = true, Error = "Character available for the GM or character creator only" };

            return new Result<CharacterDisplayDto> { Value = _mapper.Map<CharacterDisplayDto>(character) };
        }
        catch (Exception)
        {
            return new Result<CharacterDisplayDto> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> CreateCharacterAsync(CharacterCreateDto characterCreate, string userName)
    {
        try
        {
            var character = _mapper.Map<Character>(characterCreate);
            character.Id = Guid.NewGuid();

            var user = await _userManager.FindByNameAsync(userName);
            if (user is null)
                return new Result<object> { IsError = true, Error = "User not found" };

            character.IdApplicationUser = user.Id;
            character.ApplicationUser = user;

            var room = await _context.Rooms.FirstOrDefaultAsync(existingRoom => existingRoom.Id == characterCreate.IdRoom);
            if (room is null)
                return new Result<object> { IsError = true, Error = "Room not found" };
            if (_context.RequestedRoomId != room.Id || !await _context.IsCurrentUserMemberOfRoomAsync(room.Id))
                return new Result<object> { IsError = true, Error = "You are not a member of this room" };

            var cult = await _context.Cults.FirstOrDefaultAsync(rule => rule.Id == characterCreate.CultId);
            if (cult is null)
                return new Result<object> { IsError = true, Error = "Cult not found" };

            var culture = await _context.Cultures.FirstOrDefaultAsync(rule => rule.Id == characterCreate.CultureId);
            if (culture is null)
                return new Result<object> { IsError = true, Error = "Culture not found" };

            var concept = await _context.Concepts.FirstOrDefaultAsync(rule => rule.Id == characterCreate.ConceptId);
            if (concept is null)
                return new Result<object> { IsError = true, Error = "Concept not found" };

            var rank = await _context.Ranks.FirstOrDefaultAsync(rule => rule.Id == characterCreate.RankId);
            if (rank is null)
                return new Result<object> { IsError = true, Error = "Rank not found" };

            character.Room = room;
            character.Cult = cult;
            character.Culture = culture;
            character.Concept = concept;
            character.Rank = rank;

            _context.Characters.Add(character);

            foreach (var attrDto in characterCreate.Attributes)
            {
                var attribute = await _context.Attributes.FirstOrDefaultAsync(rule => rule.Id == attrDto.AttributeId);
                if (attribute is null)
                    return new Result<object> { IsError = true, Error = "Attribute not found" };

                _context.CharacterAttributes.Add(new CharacterAttribute
                {
                    CharacterId = character.Id,
                    Character = character,
                    AttributeId = attrDto.AttributeId,
                    Attribute = attribute,
                    Level = attrDto.Level
                });
            }

            foreach (var skillDto in characterCreate.Skills)
            {
                var skill = await _context.Skills.FirstOrDefaultAsync(rule => rule.Id == skillDto.SkillId);
                if (skill is null)
                    return new Result<object> { IsError = true, Error = "Skill not found" };

                _context.CharacterSkills.Add(new CharacterSkill
                {
                    CharacterId = character.Id,
                    Character = character,
                    SkillId = skillDto.SkillId,
                    Skill = skill,
                    Level = skillDto.Level
                });
            }

            foreach (var bgDto in characterCreate.Backgrounds)
            {
                var background = await _context.Backgrounds.FirstOrDefaultAsync(rule => rule.Id == bgDto.BackgroundId);
                if (background is null)
                    return new Result<object> { IsError = true, Error = "Background not found" };

                _context.CharacterBackgrounds.Add(new CharacterBackground
                {
                    CharacterId = character.Id,
                    Character = character,
                    BackgroundId = bgDto.BackgroundId,
                    Background = background,
                    Level = bgDto.Level
                });
            }

            foreach (var cpDto in characterCreate.Potentials)
            {
                var potential = await _context.Potentials.FirstOrDefaultAsync(rule => rule.Id == cpDto.PotentialId);
                if (potential is null)
                    return new Result<object> { IsError = true, Error = "Potential not found" };

                _context.CharacterPotentials.Add(new CharacterPotential
                {
                    CharacterId = character.Id,
                    Character = character,
                    PotentialId = cpDto.PotentialId,
                    Potential = potential,
                    Level = cpDto.Level
                });
            }

            await _context.SaveChangesAsync();

            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    private async Task<Character?> FindCharacterInRoomAsync(Guid characterId, Guid roomId)
    {
        if (_context.RequestedRoomId != roomId || !await _context.IsCurrentUserMemberOfRoomAsync(roomId))
            return null;

        return await _context.Characters
            .FirstOrDefaultAsync(character => character.Id == characterId && character.IdRoom == roomId);
    }

    public async Task<Result<object>> UpdateCharacterBasicInfosAsync(CharacterBasicInfosEditDto characterBasicInfosEditDto, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterBasicInfosEditDto.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            _mapper.Map(characterBasicInfosEditDto, existingCharacter);

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterBasicInfosEditDto.Id);
            return new Result<object> { Value = null};
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }

    }

    public async Task<Result<object>> UpdateCharacterChroniclerMoneyAsync(IdIntEditDto characterChroniclerMoney, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterChroniclerMoney.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            existingCharacter.ChroniclerMoney = characterChroniclerMoney.Value;

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterChroniclerMoney.Id);
            return new Result<object> { Value = null};
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true , Error = "A server error occured"};
        }

    }

    public async Task<Result<object>> UpdateCharacterCurrentSporeInfestationAsync(IdIntEditDto characterCurrentSporeInfestation, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterCurrentSporeInfestation.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            existingCharacter.CurrentSporeInfestation = characterCurrentSporeInfestation.Value;

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterCurrentSporeInfestation.Id);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateCharacterDinarAsync(IdIntEditDto characterDinar, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterDinar.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            existingCharacter.DinarMoney = characterDinar.Value;

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterDinar.Id);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }

    }

    public async Task<Result<object>> UpdateCharacterEgoAsync(IdIntEditDto characterEgo, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterEgo.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            existingCharacter.Ego = characterEgo.Value;

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterEgo.Id);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateCharacterFleshWoundsAsync(IdIntEditDto characterFleshWounds, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterFleshWounds.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            existingCharacter.FleshWounds = characterFleshWounds.Value;

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterFleshWounds.Id);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateCharacterNotesAsync(IdStringEditDto characterNotes, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterNotes.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            existingCharacter.Notes = characterNotes.Value;

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterNotes.Id);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateCharacterInventoryNotesAsync(IdStringEditDto characterInventoryNotes, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterInventoryNotes.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            existingCharacter.InventoryNotes = characterInventoryNotes.Value;
            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterInventoryNotes.Id);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateCharacterPermanentSporeInfestationAsync(IdIntEditDto characterPermanentSporeInfestation, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterPermanentSporeInfestation.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            existingCharacter.PermanentSporeInfestation = characterPermanentSporeInfestation.Value;

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterPermanentSporeInfestation.Id);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateCharacterRankAsync(IdGuidEditDto characterRank, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterRank.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            var newRank = await _context.Ranks
                .FirstOrDefaultAsync(r => r.Id == characterRank.Value);
            if (newRank is null)
                return new Result<object> { IsError = true, Error = "Rank not found" };

            existingCharacter.Rank = newRank;
            existingCharacter.RankId = characterRank.Value;

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterRank.Id);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateCharacterTraumaAsync(IdIntEditDto characterTrauma, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterTrauma.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            existingCharacter.Trauma = characterTrauma.Value;

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterTrauma.Id);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateCharacterXpAsync(IdIntEditDto characterXp, Guid roomId)
    {
        try
        {
            var existingCharacter = await FindCharacterInRoomAsync(characterXp.Id, roomId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            existingCharacter.Experience = characterXp.Value;

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterXp.Id);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }

    }

    public async Task<Result<object>> SetCharacterAvatarAsync(Guid characterId, Guid roomId, IFormFile file, string userName)
    {
        try
        {
            var character = await FindCharacterInRoomAsync(characterId, roomId);
            if (character is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            var user = await _userManager.FindByNameAsync(userName);
            if (user is null)
                return new Result<object> { IsError = true, Error = "User not found" };
            if (character.IdApplicationUser != user.Id && !await _context.UserRooms.AnyAsync(ur =>
                    ur.IdApplicationUser == user.Id && ur.IdRoom == character.IdRoom && ur.IsGM))
                return new Result<object> { IsError = true, Error = "Character available for the GM or character creator only" };

            if (file.Length == 0)
                return new Result<object> { IsError = true, Error = "No file provided" };
            if (file.Length > MaxAvatarSizeBytes)
                return new Result<object> { IsError = true, Error = "File too large (max 2 MB)" };

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedAvatarExtensions.Contains(extension))
                return new Result<object> { IsError = true, Error = "Only JPG, PNG or WEBP allowed" };

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var resized = ImageProcessing.ResizeCover(ms.ToArray(), RequiredAvatarWidth, RequiredAvatarHeight, out var imgError);
            if (resized is null)
                return new Result<object> { IsError = true, Error = imgError ?? "An error occurred while processing the image" };

            Directory.CreateDirectory(_characterAvatarsFolder);
            var fileName = $"{characterId}.jpg";
            var fullPath = Path.Combine(_characterAvatarsFolder, fileName);

            foreach (var old in Directory.GetFiles(_characterAvatarsFolder, $"{characterId}.*"))
                File.Delete(old);

            await File.WriteAllBytesAsync(fullPath, resized);

            character.AvatarName = fileName;
            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterId);

            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> RemoveCharacterAvatarAsync(Guid characterId, Guid roomId, string userName)
    {
        try
        {
            var character = await FindCharacterInRoomAsync(characterId, roomId);
            if (character is null)
                return new Result<object> { IsError = true, Error = "Character not found or room access denied" };

            var user = await _userManager.FindByNameAsync(userName);
            if (user is null)
                return new Result<object> { IsError = true, Error = "User not found" };
            if (character.IdApplicationUser != user.Id && !await _context.UserRooms.AnyAsync(ur =>
                    ur.IdApplicationUser == user.Id && ur.IdRoom == character.IdRoom && ur.IsGM))
                return new Result<object> { IsError = true, Error = "Character available for the GM or character creator only" };

            if (character.AvatarName is not null)
            {
                var fullPath = Path.Combine(_characterAvatarsFolder, character.AvatarName);
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }

            character.AvatarName = null;
            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterId);

            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> DeleteCharacterAsync(Guid roomId, string userName)
    {
        if (_context.RequestedRoomId != roomId || !await _context.IsCurrentUserMemberOfRoomAsync(roomId))
            return new Result<object> { IsError = true, Error = "You are not a member of this room" };

        var user = await _userManager.FindByNameAsync(userName);
        if (user is null)
            return new Result<object> { IsError = true, Error = "User not found" };

        var character = await _context.Characters
               .Include(c => c.CharacterAttributes)
               .Include(c => c.CharacterSkills)
               .Include(c => c.CharacterBackgrounds)
               .Include(c => c.CharacterPontentials)
               .FirstOrDefaultAsync(c => c.IdRoom == roomId && c.IdApplicationUser == user.Id);
        if (character is null)
            return new Result<object> { IsError = true, Error = "Character not found" };

        if (character.AvatarName is not null)
        {
            var avatarPath = Path.Combine(_characterAvatarsFolder, character.AvatarName);
            if (File.Exists(avatarPath))
                File.Delete(avatarPath);
        }

        // Here we have to delete the Character Attributes and SavedRolls manually because we can't put an OnDelete.Cascade in the configuration
        var savedRolls = await _context.CharacterSavedDiceRolls
            .Where(sr => sr.CharacterId == character.Id)
            .ToListAsync();
        _context.CharacterSavedDiceRolls.RemoveRange(savedRolls);

        _context.CharacterAttributes.RemoveRange(character.CharacterAttributes);
        _context.Characters.Remove(character);
        await _context.SaveChangesAsync();
        return new Result<object> { Value = null };
    }
}
