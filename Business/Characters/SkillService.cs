using AutoMapper;
using DataAccessLayer;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Domain.Characters;
using Domain.NPCs;
using Microsoft.EntityFrameworkCore;

namespace Business.Characters;
public interface ISkillService
{
    Task<Result<List<SkillDto>>> GetAllSkillsAsync(bool hideUniversalRule = false);
    Task<Result<SkillDto>> GetSkillByIdAsync(Guid id);
    Task<Result<object>> CreateSkillAsync(SkillCreateDto skillCreate);
    Task<Result<object>> UpdateSkillAsync(SkillDto skill);
    Task<Result<object>> DeleteSkillAsync(Guid id);
}
public class SkillService(ApplicationDbContext context, IMapper mapper) : ISkillService
{
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;

    public async Task<Result<List<SkillDto>>> GetAllSkillsAsync(bool hideUniversalRule = false)
    {
        try
        {
            var query = _context.Skills
                .Include(s => s.CAttribute)
                .OrderBy(s => s.Name)
                .AsQueryable();
            if(_context.IsGmDashboard && hideUniversalRule)
                query = query.Where(s => s.IdGm == _context.CurrentUserId);
            var skills = await query.ToListAsync();
            return new Result<List<SkillDto>> { Value = _mapper.Map<List<SkillDto>>(skills) };
        }
        catch (Exception)
        {
            return new Result<List<SkillDto>> { IsError = true, Error = "A server error occurred" };
        }

    }

    public async Task<Result<SkillDto>> GetSkillByIdAsync(Guid id)
    {
        try
        {
            var skill = await _context.Skills
                .Include(s => s.CAttribute)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (skill is null)
                return new Result<SkillDto> { IsError = true, Error = "Skill not found" };

            return new Result<SkillDto> { Value = _mapper.Map<SkillDto>(skill) };
        }
        catch (Exception)
        {
            return new Result<SkillDto> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> CreateSkillAsync(SkillCreateDto skillCreate)
    {
        try
        {
            var skill = _mapper.Map<Skill>(skillCreate);

            // Ensure IsFocusOriented comes from parent Attribute
            var parentAttribute = await _context.Attributes
                .FirstOrDefaultAsync(a => a.Id == skillCreate.CAttributeId);
            if (parentAttribute is null)
                return new Result<object> { IsError = true, Error = "Parent attribute not found" };

            skill.CAttribute = parentAttribute;
            skill.IsFocusOriented = parentAttribute.IsFocusOriented;

            _context.Skills.Add(skill);
            await _context.SaveChangesAsync();

            //Add new skill to all existing characters and npcs in GM rooms
            var characterQuery = _context.Characters.AsQueryable();
            if (skill.IdGm is not null)
            {
                var gmId = skill.IdGm;
                characterQuery = characterQuery.Where(character => character.Room.UserRooms.Any(userRoom => userRoom.IdApplicationUser == gmId && userRoom.IsGM));
            }

            var characters = await characterQuery.ToListAsync();
            foreach (var character in characters)
            {
                _context.CharacterSkills.Add(new CharacterSkill
                {
                    CharacterId = character.Id,
                    SkillId = skill.Id,
                    Level = 0
                });
            }

            // Keep GM-only skills off the shared base NPC templates.
            var baseNpcs = await _context.BaseNPCs.Where(npc => npc.IdGm == skill.IdGm).ToListAsync();
            foreach (var baseNpc in baseNpcs)
            {
                _context.BaseNPCSkills.Add(new BaseNPCSkill
                {
                    BaseNPCId = baseNpc.Id,
                    SkillId = skill.Id,
                    Level = 0
                });
            }

            //Link the new skill only to NPCs in rooms owned by its GM.
            var npcQuery = _context.NPCs.AsQueryable();
            if (skill.IdGm is not null)
            {
                var gmId = skill.IdGm;
                npcQuery = npcQuery.Where(npc => npc.Room.UserRooms.Any(userRoom => userRoom.IdApplicationUser == gmId && userRoom.IsGM));
            }

            var npcs = await npcQuery.ToListAsync();
            foreach (var npc in npcs)
            {
                _context.NPCSkills.Add(new NPCSkill
                {
                    NPCId = npc.Id,
                    SkillId = skill.Id,
                    Level = 0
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

    public async Task<Result<object>> UpdateSkillAsync(SkillDto skill)
    {
        try
        {
            var existing = await _context.Skills
                .Include(s => s.CAttribute)
                .FirstOrDefaultAsync(a => a.Id == skill.Id);
            if (existing is null)
                return new Result<object> { IsError = true, Error = "Skill not found" };

            _mapper.Map(skill, existing);

            var parentAttribute = await _context.Attributes
                .FirstOrDefaultAsync(a => a.Id == skill.CAttributeId);
            if (parentAttribute is null)
                return new Result<object> { IsError = true, Error = "Parent attribute not found" };

            existing.CAttribute = parentAttribute;
            existing.IsFocusOriented = parentAttribute.IsFocusOriented;

            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> DeleteSkillAsync(Guid id)
    {
        try
        {
            var existingSkill = await _context.Skills
                .Include(s => s.CAttribute)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (existingSkill is null)
                return new Result<object> { IsError = true, Error = "Skill not found" };

            //Delete CharacterSkills and NPCSkills linked to this skill
            _context.CharacterSkills.RemoveRange(_context.CharacterSkills.Where(cs => cs.SkillId == existingSkill.Id));
            _context.BaseNPCSkills.RemoveRange(_context.BaseNPCSkills.Where(ns => ns.SkillId == existingSkill.Id));
            _context.NPCSkills.RemoveRange(_context.NPCSkills.Where(ns => ns.SkillId == existingSkill.Id));

            //Delete potential prerequisites depending on the skill (Cascade delete unusable du to circling references)
            _context.PotentialPrerequisites.RemoveRange(_context.PotentialPrerequisites.Where(pp => pp.SkillRequiredId == id));

            _context.Skills.Remove(existingSkill);
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }
}
