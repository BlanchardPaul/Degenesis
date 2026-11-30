using AutoMapper;
using Business.Hubs;
using DataAccessLayer;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD.Inventory;
using Domain.Characters.Inventory;
using Microsoft.EntityFrameworkCore;

namespace Business.Characters.Inventory;

public interface ICharacterProtectionService
{
    Task<Result<List<CharacterProtectionDto>>> GetByCharacterIdAsync(Guid characterId);
    Task<Result<object>> CreateAsync(CharacterProtectionCreateDto characterProtection);
    Task<Result<object>> UpdateAsync(CharacterProtectionDto characterProtection, Guid roomId);
    Task<Result<object>> DeleteAsync(Guid id, Guid roomId);
}

public class CharacterProtectionService(ApplicationDbContext context, IMapper mapper, IRoomBroadcastService broadcast) : ICharacterProtectionService
{
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;
    private readonly IRoomBroadcastService _broadcast = broadcast;

    public async Task<Result<List<CharacterProtectionDto>>> GetByCharacterIdAsync(Guid characterId)
    {
        try
        {
            var characterProtections =
                await _context.CharacterProtections
                .Where(cp => cp.CharacterId == characterId)
                .Include(cp => cp.Protection)
                .ToListAsync();
            return new Result<List<CharacterProtectionDto>> { Value = _mapper.Map<List<CharacterProtectionDto>>(characterProtections) };
        }
        catch(Exception)
        {
            return new Result<List<CharacterProtectionDto>> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> CreateAsync(CharacterProtectionCreateDto characterProtectionCreate)
    {
        try
        {
            var characterProtection = _mapper.Map<CharacterProtection>(characterProtectionCreate);

            var existingCharacter = await _context.Characters.FirstOrDefaultAsync(character => character.Id == characterProtection.CharacterId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found" };
            if (_context.RequestedRoomId != existingCharacter.IdRoom || !await _context.IsCurrentUserMemberOfRoomAsync(existingCharacter.IdRoom))
                return new Result<object> { IsError = true, Error = "You are not a member of this room" };

            var existingProtection = await _context.Protections.FirstOrDefaultAsync(rule => rule.Id == characterProtection.ProtectionId);
            if (existingProtection is null)
                return new Result<object> { IsError = true, Error = "Protection not found" };

            characterProtection.Character = existingCharacter;
            characterProtection.Protection = existingProtection;

            // Set the Encumbrance, Qualities, Slots based on the Protection entity
            characterProtection.Encumbrance = characterProtection.Protection.Encumbrance;
            characterProtection.Qualities = characterProtection.Protection.Qualities;
            characterProtection.Slots = characterProtection.Protection.Slots;

            _context.CharacterProtections.Add(characterProtection);
            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterProtection.CharacterId);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateAsync(CharacterProtectionDto characterProtectionDto, Guid roomId)
    {
        try
        {
            if (_context.RequestedRoomId != roomId || !await _context.IsCurrentUserMemberOfRoomAsync(roomId))
                return new Result<object> { IsError = true, Error = "You are not a member of this room" };

            var existing = await _context.CharacterProtections
                .Include(protection => protection.Character)
                .FirstOrDefaultAsync(protection => protection.Id == characterProtectionDto.Id);
            if (existing is null || existing.Character.IdRoom != roomId)
                return new Result<object> { IsError = true, Error = "CharacterProtection not found" };
            _mapper.Map(characterProtectionDto, existing);

            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(existing.CharacterId);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> DeleteAsync(Guid id, Guid roomId)
    {
        try
        {
            if (_context.RequestedRoomId != roomId || !await _context.IsCurrentUserMemberOfRoomAsync(roomId))
                return new Result<object> { IsError = true, Error = "You are not a member of this room" };

            var existing = await _context.CharacterProtections
                .Include(protection => protection.Character)
                .FirstOrDefaultAsync(protection => protection.Id == id);
            if (existing is null || existing.Character.IdRoom != roomId)
                return new Result<object> { IsError = true, Error = "CharacterProtection not found" };
            _context.CharacterProtections.Remove(existing);
            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(existing.CharacterId);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }
}
