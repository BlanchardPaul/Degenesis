using AutoMapper;
using DataAccessLayer;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Domain.Characters;
using Microsoft.EntityFrameworkCore;

namespace Business.Characters;

public interface IRankService
{
    Task<Result<List<RankDto>>> GetAllRanksAsync(bool hideUniversalRule = false);
    Task<Result<RankDto>> GetRankByIdAsync(Guid id);
    Task<Result<object>> CreateRankAsync(RankCreateDto rankCreate);
    Task<Result<object>> UpdateRankAsync(RankDto rank);
    Task<Result<object>> DeleteRankAsync(Guid id);
}

public class RankService(ApplicationDbContext context, IMapper mapper) : IRankService
{
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;

    public async Task<Result<List<RankDto>>> GetAllRanksAsync(bool hideUniversalRule = false)
    {
        try
        {
            var query = _context.Ranks
                .OrderBy(r => r.Name)
                .Include(r => r.PrerequisiteGroups)
                    .ThenInclude(group => group.Conditions)
                        .ThenInclude(condition => condition.AttributeRequired)
                .Include(r => r.PrerequisiteGroups)
                    .ThenInclude(group => group.Conditions)
                        .ThenInclude(condition => condition.SkillRequired)
                .Include(r => r.PrerequisiteGroups)
                    .ThenInclude(group => group.Conditions)
                        .ThenInclude(condition => condition.BackgroundRequired)
                .Include(r => r.Cult)
                .Include(r => r.ParentRanks)
                .AsQueryable();
            if(_context.IsGmDashboard && hideUniversalRule)
                query = query.Where(r => r.IdGm == _context.CurrentUserId);
            var ranks = await query.ToListAsync();

            return new Result<List<RankDto>> { Value = [.. ranks.Select(rank => _mapper.Map<RankDto>(rank))] };
        }
        catch (Exception)
        {
            return new Result<List<RankDto>> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<RankDto>> GetRankByIdAsync(Guid id)
    {
        try
        {
            var rank = await _context.Ranks
                .Include(r => r.PrerequisiteGroups)
                    .ThenInclude(group => group.Conditions)
                        .ThenInclude(condition => condition.AttributeRequired)
                .Include(r => r.PrerequisiteGroups)
                    .ThenInclude(group => group.Conditions)
                        .ThenInclude(condition => condition.SkillRequired)
                .Include(r => r.PrerequisiteGroups)
                    .ThenInclude(group => group.Conditions)
                        .ThenInclude(condition => condition.BackgroundRequired)
                .Include(r => r.Cult)
                .Include(r => r.ParentRanks)
                .FirstOrDefaultAsync(r => r.Id == id) 
                ?? throw new Exception("Rank not found");

            return new Result<RankDto> { Value = _mapper.Map<RankDto>(rank) };
        }
        catch (Exception)
        {
            return new Result<RankDto> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> CreateRankAsync(RankCreateDto rankCreate)
    {        
        try
        {
            var rank = _mapper.Map<Rank>(rankCreate);

            foreach (var prerequisiteGroup in rankCreate.PrerequisiteGroups.Where(group => group.Conditions.Count != 0))
            {
                var group = new RankPrerequisiteGroup { Order = prerequisiteGroup.Order };
                foreach (var condition in prerequisiteGroup.Conditions)
                {
                    var existingPrerequisite = await _context.RankPrerequisites.FindAsync(condition.Id);
                    if (existingPrerequisite is null)
                        return new Result<object> { IsError = true, Error = "Prerequisite not found" };

                    group.Conditions.Add(existingPrerequisite);
                }

                rank.PrerequisiteGroups.Add(group);
            }

            var cult = await _context.Cults
                .FirstOrDefaultAsync(c => c.Id == rankCreate.CultId);
            if (cult is null)
                return new Result<object> { IsError = true, Error = "Cult not found" };
            rank.Cult = cult;

            rank.ParentRanks.Clear();
            foreach (var parentRankId in rankCreate.ParentRankIds)
            {
                var parentRank = await _context.Ranks.FindAsync(parentRankId);
                if (parentRank is null)
                    return new Result<object> { IsError = true, Error = "Parent rank not found" };
                rank.ParentRanks.Add(parentRank);
            }

            _context.Ranks.Add(rank);
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateRankAsync(RankDto rankDto)
    {
        try
        {
            var existingRank = await _context.Ranks
                .Include(r => r.PrerequisiteGroups)
                    .ThenInclude(group => group.Conditions)
                .Include(r => r.Cult)
                .Include(r => r.ParentRanks)
                .FirstOrDefaultAsync(r => r.Id == rankDto.Id);
            if (existingRank is null)
                return new Result<object> { IsError = true, Error = "Rank not found" };

            _mapper.Map(rankDto, existingRank);

            existingRank.PrerequisiteGroups.Clear();
            foreach (var prerequisiteGroup in rankDto.PrerequisiteGroups.Where(group => group.Conditions.Count != 0))
            {
                var group = new RankPrerequisiteGroup { Order = prerequisiteGroup.Order };
                foreach (var condition in prerequisiteGroup.Conditions)
                {
                    var existingPrerequisite = await _context.RankPrerequisites.FindAsync(condition.Id);
                    if (existingPrerequisite is null)
                        return new Result<object> { IsError = true, Error = "Prerequisite not found" };
                    group.Conditions.Add(existingPrerequisite);
                }

                existingRank.PrerequisiteGroups.Add(group);
            }

            var cult = await _context.Cults
                .FirstOrDefaultAsync(c => c.Id == rankDto.CultId);
            if (cult is null)
                return new Result<object> { IsError = true, Error = "Cult not found" };
            existingRank.Cult = cult;

            existingRank.ParentRanks.Clear();
            foreach (var parentRankId in rankDto.ParentRankIds)
            {
                if (parentRankId == existingRank.Id)
                    return new Result<object> { IsError = true, Error = "A rank cannot be its own parent" };

                var parentRank = await _context.Ranks.FindAsync(parentRankId);
                if (parentRank is null)
                    return new Result<object> { IsError = true, Error = "Parent rank not found" };
                existingRank.ParentRanks.Add(parentRank);
            }

            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> DeleteRankAsync(Guid id)
    {
        try
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var ranks = await _context.Ranks
                .Include(r => r.ParentRanks)
                .ToListAsync();

            // Delete ranks children of the one being deleted
            var rootRank = ranks.FirstOrDefault(r => r.Id == id);
            if (rootRank is null)
                return new Result<object> { IsError = true, Error = "Rank not found" };

            var ranksToDelete = new HashSet<Guid> { id };
            var ranksToVisit = new Queue<Guid>();
            ranksToVisit.Enqueue(id);

            while (ranksToVisit.Count > 0)
            {
                var parentId = ranksToVisit.Dequeue();
                foreach (var dependent in ranks.Where(r => r.ParentRanks.Any(parent => parent.Id == parentId)))
                {
                    if (ranksToDelete.Add(dependent.Id))
                        ranksToVisit.Enqueue(dependent.Id);
                }
            }

            var entitiesToDelete = ranks.Where(r => ranksToDelete.Contains(r.Id)).ToList();

            foreach (var rank in entitiesToDelete)
                rank.ParentRanks.Clear();

            //Delete potential prerequisite deoending of the rank being deleted
            var potentialPrerequisitesToDelete = _context.PotentialPrerequisites.Where(pp => pp.RankRequiredId == id);
            _context.PotentialPrerequisites.RemoveRange(potentialPrerequisitesToDelete);

            _context.Ranks.RemoveRange(entitiesToDelete);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }
}
