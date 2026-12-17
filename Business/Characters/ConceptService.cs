using AutoMapper;
using DataAccessLayer;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Domain.Characters;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Business.Characters;

public interface IConceptService
{
    Task<Result<ConceptDto>> GetConceptByIdAsync(Guid id);
    Task<Result<List<ConceptDto>>> GetAllConceptsAsync();
    Task<Result<object>> CreateConceptAsync(ConceptCreateDto conceptCreate);
    Task<Result<object>> UpdateConceptAsync(ConceptDto conceptDto);
    Task<Result<object>> SetConceptLogoAsync(Guid conceptId, IFormFile file);
    Task<Result<object>> RemoveConceptLogoAsync(Guid conceptId);
    Task<Result<object>> DeleteConceptAsync(Guid id);
}

public class ConceptService(ApplicationDbContext context, IMapper mapper, IWebHostEnvironment env) : IConceptService
{
    private readonly string _conceptImagesFolder = Path.Combine(env.WebRootPath!, "concept-images");
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;

    private const int RequiredImageWidth = 150;
    private const int RequiredImageHeight = 150;
    private const long MaxImageSizeBytes = 2 * 1024 * 1024;
    private static readonly string[] AllowedImageExtensions = [".png"];

    public async Task<Result<ConceptDto>> GetConceptByIdAsync(Guid id)
    {
        try
        {
            var concept = await _context.Concepts
                .Include(c => c.BonusAttribute)
                .Include(c => c.BonusSkills)
                .FirstOrDefaultAsync(c => c.Id == id);
            if(concept is null)
                return new Result<ConceptDto> { IsError = true, Error = "Concept not found" };

            return new Result<ConceptDto> { Value = _mapper.Map<ConceptDto>(concept) };
        }
        catch (Exception)
        {
            return new Result<ConceptDto> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<List<ConceptDto>>> GetAllConceptsAsync()
    {
        try
        {
            var query = _context.Concepts
                .Include(c => c.BonusAttribute)
                .Include(c => c.BonusSkills)
                .OrderBy(c => c.Order)
                .ThenBy(c => c.Name)
                .AsQueryable();
            if (_context.IsGmDashboard) query = query.Where(c => c.IdGm == _context.CurrentUserId);
            var concepts = await query.ToListAsync();
            return new Result<List<ConceptDto>> { Value = _mapper.Map<List<ConceptDto>>(concepts) };
        }
        catch (Exception)
        {
            return new Result<List<ConceptDto>> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> CreateConceptAsync(ConceptCreateDto conceptCreate)
    {
        try
        {
            var concept = _mapper.Map<Concept>(conceptCreate);

            var attribute = await _context.Attributes
                .FirstOrDefaultAsync(a => a.Id == conceptCreate.BonusAttributeId);
            if (attribute is null)
                return new Result<object> { IsError = true, Error = "Attribute not found" };

            concept.BonusAttribute = attribute;

            foreach (var skillDto in conceptCreate.BonusSkills)
            {
                var existingSkill = await _context.Skills
                    .FirstOrDefaultAsync(s => s.Id == skillDto.Id);
                if (existingSkill is null)
                    return new Result<object> { IsError = true, Error = "Skill not found" };

                concept.BonusSkills.Add(existingSkill);
            }

            _context.Concepts.Add(concept);
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateConceptAsync(ConceptDto conceptDto)
    {

        try
        {
            var existingConcept = await _context.Concepts
                .Include(c => c.BonusAttribute)
                .Include(c => c.BonusSkills)
                .FirstOrDefaultAsync(c => c.Id == conceptDto.Id);
            if (existingConcept is null)
                return new Result<object> { IsError = true, Error = "Concept not found" };

            var attribute = await _context.Attributes
                .FirstOrDefaultAsync(a => a.Id == conceptDto.BonusAttributeId);
            if (attribute is null)
                return new Result<object> { IsError = true, Error = "Attribute not found" };

            existingConcept.Name = conceptDto.Name;
            existingConcept.Order = conceptDto.Order;
            existingConcept.Description = conceptDto.Description;
            existingConcept.BonusAttribute = attribute;

            existingConcept.BonusSkills.Clear();
            foreach (var skillDto in conceptDto.BonusSkills)
            {
                var existingSkill = await _context.Skills
                    .FirstOrDefaultAsync(s => s.Id == skillDto.Id);
                if (existingSkill is null)
                    return new Result<object> { IsError = true, Error = "Skill not found" };

                existingConcept.BonusSkills.Add(existingSkill);
            }

            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> SetConceptLogoAsync(Guid conceptId, IFormFile file)
    {
        try
        {
            var concept = await _context.Concepts.FindAsync(conceptId);
            if (concept is null)
                return new Result<object> { IsError = true, Error = "Concept not found" };

            if (file.Length == 0)
                return new Result<object> { IsError = true, Error = "No logo provided" };
            if (file.Length > MaxImageSizeBytes)
                return new Result<object> { IsError = true, Error = "Logo too large (max 2 MB)" };

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(extension))
                return new Result<object> { IsError = true, Error = "Only PNG logos are allowed" };

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var resized = ImageProcessing.ResizeContainPng(ms.ToArray(), RequiredImageWidth, RequiredImageHeight, out var imgError);
            if (resized is null)
                return new Result<object> { IsError = true, Error = imgError ?? "An error occurred while processing the image" };

            Directory.CreateDirectory(_conceptImagesFolder);
            var fileName = $"{conceptId}.png";
            var fullPath = Path.Combine(_conceptImagesFolder, fileName);

            foreach (var old in Directory.GetFiles(_conceptImagesFolder, $"{conceptId}.*"))
                File.Delete(old);

            await File.WriteAllBytesAsync(fullPath, resized);

            concept.LogoName = fileName;
            await _context.SaveChangesAsync();

            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> RemoveConceptLogoAsync(Guid conceptId)
    {
        try
        {
            var concept = await _context.Concepts.FindAsync(conceptId);
            if (concept is null)
                return new Result<object> { IsError = true, Error = "Concept not found" };

            if (concept.LogoName is not null)
            {
                try
                {
                    var fullPath = Path.Combine(_conceptImagesFolder, concept.LogoName);
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }
                catch { /* Don't break everything if the file is already missing. */ }
            }

            concept.LogoName = null;
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> DeleteConceptAsync(Guid id)
    {
        try
        {
            var concept = await _context.Concepts
                .Include(c => c.BonusSkills)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (concept is null)
                return new Result<object> { IsError = true, Error = "Concept not found" };

            if (concept.LogoName is not null)
            {
                try
                {
                    var fullPath = Path.Combine(_conceptImagesFolder, concept.LogoName);
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }
                catch { /* Ignore file system errors during concept deletion. */ }
            }

            var conceptSkills = _context.Set<ConceptSkill>().Where(cs => cs.ConceptId == id);
            _context.Set<ConceptSkill>().RemoveRange(conceptSkills);

            _context.Concepts.Remove(concept);
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }
}
