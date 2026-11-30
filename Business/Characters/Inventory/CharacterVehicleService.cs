using AutoMapper;
using Business.Hubs;
using DataAccessLayer;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD.Inventory;
using Domain.Characters.Inventory;
using Microsoft.EntityFrameworkCore;

namespace Business.Characters.Inventory;

public interface ICharacterVehicleService
{
    Task<Result<List<CharacterVehicleDto>>> GetByCharacterIdAsync(Guid characterId);
    Task<Result<object>> CreateAsync(CharacterVehicleCreateDto characterVehicle);
    Task<Result<object>> UpdateAsync(CharacterVehicleDto characterVehicle, Guid roomId);
    Task<Result<object>> DeleteAsync(Guid id, Guid roomId);
}

public class CharacterVehicleService(ApplicationDbContext context, IMapper mapper, IRoomBroadcastService broadcast) : ICharacterVehicleService
{
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;
    private readonly IRoomBroadcastService _broadcast = broadcast;

    public async Task<Result<List<CharacterVehicleDto>>> GetByCharacterIdAsync(Guid characterId)
    {
        try
        {
            var characterVehicles =
                await _context.CharacterVehicles
                .Where(cv => cv.CharacterId == characterId)
                .Include(cv => cv.Vehicle)
                    .ThenInclude(v => v.VehicleType)
                .Include(cv => cv.Vehicle)
                    .ThenInclude(v => v.Cult)
                .ToListAsync();

            return new Result<List<CharacterVehicleDto>> { Value = _mapper.Map<List<CharacterVehicleDto>>(characterVehicles) };
        }
        catch (Exception)
        {
            return new Result<List<CharacterVehicleDto>> { IsError = true, Error = "A server error occurred" };
        }

    }

    public async Task<Result<object>> CreateAsync(CharacterVehicleCreateDto characterVehicleCreate)
    {
        try
        {
            var characterVehicle = _mapper.Map<CharacterVehicle>(characterVehicleCreate);

            var existingCharacter = await _context.Characters.FirstOrDefaultAsync(character => character.Id == characterVehicle.CharacterId);
            if (existingCharacter is null)
                return new Result<object> { IsError = true, Error = "Character not found" };
            if (_context.RequestedRoomId != existingCharacter.IdRoom || !await _context.IsCurrentUserMemberOfRoomAsync(existingCharacter.IdRoom))
                return new Result<object> { IsError = true, Error = "You are not a member of this room" };

            var existingVehicle = await _context.Vehicles.FirstOrDefaultAsync(rule => rule.Id == characterVehicle.VehicleId);
            if (existingVehicle is null)
                return new Result<object> { IsError = true, Error = "Vehicle not found" };

            characterVehicle.Character = existingCharacter;
            characterVehicle.Vehicle = existingVehicle;

            // Set the Slots, BodyFlesh, StructureTrauma based on the Vehicle entity
            characterVehicle.Slots = characterVehicle.Vehicle.Slots;
            characterVehicle.BodyFlesh = characterVehicle.Vehicle.BodyFlesh;
            characterVehicle.StructureTrauma = characterVehicle.Vehicle.StructureTrauma;

            _context.CharacterVehicles.Add(characterVehicle);
            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterVehicle.CharacterId);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateAsync(CharacterVehicleDto characterVehicleDto, Guid roomId)
    {
        try
        {
            if (_context.RequestedRoomId != roomId || !await _context.IsCurrentUserMemberOfRoomAsync(roomId))
                return new Result<object> { IsError = true, Error = "You are not a member of this room" };

            var characterVehicle = await _context.CharacterVehicles
                .Include(vehicle => vehicle.Character)
                .FirstOrDefaultAsync(vehicle => vehicle.Id == characterVehicleDto.Id);
            if (characterVehicle is null || characterVehicle.Character.IdRoom != roomId)
                return new Result<object> { IsError = true, Error = "CharacterVehicle not found" };
            _mapper.Map(characterVehicleDto, characterVehicle);
            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterVehicle.CharacterId);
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

            var characterVehicle = await _context.CharacterVehicles
                .Include(vehicle => vehicle.Character)
                .FirstOrDefaultAsync(vehicle => vehicle.Id == id);
            if (characterVehicle is null || characterVehicle.Character.IdRoom != roomId)
                return new Result<object> { IsError = true, Error = "CharacterVehicle not found" };

            _context.CharacterVehicles.Remove(characterVehicle);
            await _context.SaveChangesAsync();
            await _broadcast.NotifyCharacterUpdatedAsync(characterVehicle.CharacterId);
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }
}
