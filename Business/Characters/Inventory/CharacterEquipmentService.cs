using AutoMapper;
using Business.Hubs;
using DataAccessLayer;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD.Inventory;
using Domain.Characters.Inventory;
using Microsoft.EntityFrameworkCore;

namespace Business.Characters.Inventory;

public interface ICharacterEquipmentService
{
    Task<Result<CharacterEquipmentDto>> GetByIdAsync(Guid id);
    Task<Result<List<CharacterEquipmentDto>>> GetByCharacterIdAsync(Guid characterId);
    Task<Result<object>> CreateAsync(CharacterEquipmentCreateDto characterEquipment);
    Task<Result<object>> UpdateAsync(CharacterEquipmentDto characterEquipment, Guid roomId);
    Task<Result<object>> DeleteAsync(Guid id, Guid roomId);
}

public class CharacterEquipmentService(ApplicationDbContext context, IMapper mapper, IRoomBroadcastService broadcast) : ICharacterEquipmentService
{
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;
    private readonly IRoomBroadcastService _broadcast = broadcast;

    public async Task<Result<CharacterEquipmentDto>> GetByIdAsync(Guid id)
    {
        try
        {
            var characterEquipment = await _context.CharacterEquipments
                .Include(ca => ca.Equipment)
                .FirstOrDefaultAsync(ca => ca.Id == id);
            if (characterEquipment is null)
                return new Result<CharacterEquipmentDto> { IsError = true, Error = "CharacterEquipment not found" };

            return new Result<CharacterEquipmentDto> { Value = _mapper.Map<CharacterEquipmentDto>(characterEquipment) };
        }
        catch (Exception)
        {
            return new Result<CharacterEquipmentDto> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<List<CharacterEquipmentDto>>> GetByCharacterIdAsync(Guid characterId)
    {
        try
        {
            var characterEquipments =
                await _context.CharacterEquipments
                .Where(ca => ca.CharacterId == characterId)
                .Include(ca => ca.Equipment)
                    .ThenInclude(e => e.EquipmentType)
                .ToListAsync();
            return new Result<List<CharacterEquipmentDto>> { Value = _mapper.Map<List<CharacterEquipmentDto>>(characterEquipments) };
        }
        catch (Exception)
        {
            return new Result<List<CharacterEquipmentDto>> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> CreateAsync(CharacterEquipmentCreateDto characterEquipmentCreate)
    {
        try
        {
            var characterEquipment = _mapper.Map<CharacterEquipment>(characterEquipmentCreate);

            var existingCharacter = await _context.Characters.FirstOrDefaultAsync(character => character.Id == characterEquipmentCreate.CharacterId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found" };
            if (_context.RequestedRoomId != existingCharacter.IdRoom || !await _context.IsCurrentUserMemberOfRoomAsync(existingCharacter.IdRoom))
                return new Result<object> { IsError = true, Error = "You are not a member of this room" };

            var existingEquipment = await _context.Equipments.FirstOrDefaultAsync(rule => rule.Id == characterEquipmentCreate.EquipmentId);
            if (existingEquipment is null)
                return new Result<object> { IsError = true, Error = "Equipment not found" };

            characterEquipment.Character = existingCharacter;
            characterEquipment.Equipment = existingEquipment;

            _context.CharacterEquipments.Add(characterEquipment);
            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterEquipment.CharacterId);
            return new Result<object>{ Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateAsync(CharacterEquipmentDto characterEquipment, Guid roomId)
    {
        try
        {
            if (_context.RequestedRoomId != roomId || !await _context.IsCurrentUserMemberOfRoomAsync(roomId))
                return new Result<object> { IsError = true, Error = "You are not a member of this room" };

            var existing = await _context.CharacterEquipments
                .Include(equipment => equipment.Character)
                .FirstOrDefaultAsync(equipment => equipment.Id == characterEquipment.Id);
            if (existing is null || existing.Character.IdRoom != roomId)
                return new Result<object> { IsError = true, Error = "CharacterEquipment not found" };

            _mapper.Map(characterEquipment, existing);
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

            var characterEquipment = await _context.CharacterEquipments
                .Include(equipment => equipment.Character)
                .FirstOrDefaultAsync(equipment => equipment.Id == id);
            if (characterEquipment is null || characterEquipment.Character.IdRoom != roomId)
                return new Result<object> { IsError = true, Error = "CharacterEquipment not found" };
            _context.CharacterEquipments.Remove(characterEquipment);
            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterEquipment.CharacterId);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }
}