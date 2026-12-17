using AutoMapper;
using DataAccessLayer;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Domain.Characters;
using Domain.NPCs;
using Microsoft.EntityFrameworkCore;

namespace Business.Characters;
public interface IAttributeService
{
    Task<Result<List<AttributeDto>>> GetAllAttributesAsync(bool hideUniversalRule = false);
    Task<Result<AttributeDto>> GetAttributeByIdAsync(Guid id);
    Task<Result<object>> CreateAttributeAsync(AttributeCreateDto attributeCreate);
    Task<Result<object>> UpdateAttributeAsync(AttributeDto attribute);
    Task<Result<object>> DeleteAttributeAsync(Guid id);
}

public class AttributeService(ApplicationDbContext context, IMapper mapper) : IAttributeService
{
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;

    public async Task<Result<List<AttributeDto>>> GetAllAttributesAsync(bool hideUniversalRule = false)
    {
        try
        {
            var query = _context.Attributes.OrderBy(a => a.Name).AsQueryable();

            if (_context.IsGmDashboard && hideUniversalRule) query = query.Where(a => a.IdGm == _context.CurrentUserId);
            var attributes = await query.ToListAsync();
            return new Result<List<AttributeDto>> { Value = _mapper.Map<List<AttributeDto>>(attributes) };
        }
        catch (Exception)
        {
            return new Result<List<AttributeDto>> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<AttributeDto>> GetAttributeByIdAsync(Guid id)
    {
        try
        {
            var attribute = await _context.Attributes
                .Include(a => a.Skills)
                .OrderBy(a => a.Name)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (attribute is null)
                return new Result<AttributeDto> { IsError = true,Error = "Attribute not found" };

            return new Result<AttributeDto>{ Value = _mapper.Map<AttributeDto>(attribute) };
        }
        catch (Exception)
        {
            return new Result<AttributeDto> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> CreateAttributeAsync(AttributeCreateDto attributeCreate)
    {
        try
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            var attribute = _mapper.Map<CAttribute>(attributeCreate);
            _context.Attributes.Add(attribute);
            await _context.SaveChangesAsync();

            //Link the new attribute only to characters in rooms owned by its GM.
            var characterQuery = _context.Characters.AsQueryable();
            if (attribute.IdGm is not null)
            {
                var gmId = attribute.IdGm;
                characterQuery = characterQuery.Where(character => character.Room.UserRooms.Any(userRoom => userRoom.IdApplicationUser == gmId && userRoom.IsGM));
            }

            var characters = await characterQuery.ToListAsync();
            foreach (var character in characters)
            {
                _context.CharacterAttributes.Add(new CharacterAttribute
                {
                    CharacterId = character.Id,
                    Character = character,
                    AttributeId = attribute.Id,
                    Attribute = attribute,
                    Level = 0
                });
            }

            // Keep GM-only attributes off the shared base NPC templates.
            var baseNpcs = await _context.BaseNPCs.Where(npc => npc.IdGm == attribute.IdGm).ToListAsync();
            foreach (var baseNpc in baseNpcs)
            {
                _context.BaseNPCAttributes.Add(new BaseNPCAttribute
                {
                    BaseNPCId = baseNpc.Id,
                    BaseNPC = baseNpc,
                    AttributeId = attribute.Id,
                    Attribute = attribute,
                    Level = 0
                });
            }

            //Link the new attribute only to NPCs in rooms owned by its GM.
            var npcQuery = _context.NPCs.AsQueryable();
            if (attribute.IdGm is not null)
            {
                var gmId = attribute.IdGm;
                npcQuery = npcQuery.Where(npc => npc.Room.UserRooms.Any(userRoom => userRoom.IdApplicationUser == gmId && userRoom.IsGM));
            }
                
            var npcs = await npcQuery.ToListAsync();
            foreach (var npc in npcs)
            {
                _context.NPCAttributes.Add(new NPCAttribute
                {
                    NPCId = npc.Id,
                    NPC = npc,
                    AttributeId = attribute.Id,
                    Attribute = attribute,
                    Level = 0
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception) { 
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateAttributeAsync(AttributeDto attribute)
    {
        try
        {
            var existingAttribute = await _context.Attributes
                .Include(a => a.Skills)
                .FirstOrDefaultAsync(a => a.Id == attribute.Id);

            if (existingAttribute is null)
                return new Result<object> { IsError = true, Error = "Attribute not found" };

            // Mapping ignores Skills, we don't modify them here (ecxept for IsFocusOriented)
            _mapper.Map(attribute, existingAttribute);

            // Cascade IsFocusOriented to all linked Skills
            foreach (var skill in existingAttribute.Skills)
            {
                skill.IsFocusOriented = existingAttribute.IsFocusOriented;
            }

            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception) {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> DeleteAttributeAsync(Guid id)
    {
        try
        {
            var attribute = await _context.Attributes
                .Include(a => a.Skills)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (attribute is null)
                return new Result<object> { IsError = true, Error = "Attribute not found" };

            //Delete CharacterAttributes et NPCAttributes linked to this attribute
            _context.CharacterAttributes.RemoveRange(_context.CharacterAttributes.Where(ca => ca.AttributeId == attribute.Id));
            _context.BaseNPCAttributes.RemoveRange(_context.BaseNPCAttributes.Where(na => na.AttributeId == attribute.Id));
            _context.NPCAttributes.RemoveRange(_context.NPCAttributes.Where(na => na.AttributeId == attribute.Id));

            _context.Attributes.Remove(attribute);
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null};
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }
}