using AutoMapper;
using DataAccessLayer;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Domain.Characters;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Business.Characters;

public interface ICultureService
{
    Task<Result<List<CultureDto>>> GetAllCulturesAsync();
    Task<Result<CultureDto>> GetCultureByIdAsync(Guid id);
    Task<Result<object>> CreateCultureAsync(CultureCreateDto cultureCreate);
    Task<Result<object>> UpdateCultureAsync(CultureDto culture);
    Task<Result<object>> SetCultureLogoAsync(Guid cultureId, IFormFile file);
    Task<Result<object>> RemoveCultureLogoAsync(Guid cultureId);
    Task<Result<object>> DeleteCultureAsync(Guid id);
}

public class CultureService(ApplicationDbContext context, IMapper mapper, IWebHostEnvironment env) : ICultureService
{
    private readonly string _cultureImagesFolder = Path.Combine(env.WebRootPath!, "culture-images");
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;

    private const int RequiredImageWidth = 150;
    private const int RequiredImageHeight = 150;
    private const long MaxImageSizeBytes = 2 * 1024 * 1024;

    public async Task<Result<List<CultureDto>>> GetAllCulturesAsync()
    {
        try
        {
            var query = _context.Cultures
                .Include(c => c.BonusAttributes)
                .Include(c => c.BonusSkills)
                .Include(c => c.AvailableCults)
                    .ThenInclude(ac => ac.BonusSkills)
                .OrderBy(c => c.Name)
                .AsQueryable();
            if(_context.IsGmDashboard) query = query.Where(c => c.IdGm == _context.CurrentUserId);
            var cultures = await query.ToListAsync();
            return new Result<List<CultureDto>> { Value = _mapper.Map<List<CultureDto>>(cultures) };
        }
        catch (Exception)
        {
            return new Result<List<CultureDto>> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<CultureDto>> GetCultureByIdAsync(Guid id)
    {
        try
        {
            var culture = await _context.Cultures
                .Include(c => c.BonusAttributes)
                .Include(c => c.BonusSkills)
                .Include(c => c.AvailableCults)
                    .ThenInclude(ac => ac.BonusSkills)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (culture is null)
                return new Result<CultureDto> { IsError = true, Error = "Culture not found" };

            return new Result<CultureDto> { Value = _mapper.Map<CultureDto>(culture) };
        }
        catch (Exception)
        {
            return new Result<CultureDto> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> CreateCultureAsync(CultureCreateDto cultureCreate)
    {

        try
        {
            var culture = _mapper.Map<Culture>(cultureCreate);

            foreach (var cultDto in cultureCreate.AvailableCults)
            {
                var existingCult = await _context.Cults
                    .FirstOrDefaultAsync(s => s.Id == cultDto.Id);
                if (existingCult is null)
                    return new Result<object> { IsError = true, Error = "Cult not found" };

                culture.AvailableCults.Add(existingCult);
            }

            foreach (var attributeDto in cultureCreate.BonusAttributes)
            {
                var existingAttribute = await _context.Attributes
                    .FirstOrDefaultAsync(s => s.Id == attributeDto.Id);
                if (existingAttribute is null)
                    return new Result<object> { IsError = true, Error = "Attribute not found" };

                culture.BonusAttributes.Add(existingAttribute);
            }

            foreach (var skillDto in cultureCreate.BonusSkills)
            {
                var existingSkill = await _context.Skills
                    .FirstOrDefaultAsync(s => s.Id == skillDto.Id);
                if (existingSkill is null)
                    return new Result<object> { IsError = true, Error = "Skill not found" };

                culture.BonusSkills.Add(existingSkill);
            }

            _context.Cultures.Add(culture);
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateCultureAsync(CultureDto cultureDto)
    {

        try
        {
            var existingCulture = await _context.Cultures
                .Include(c => c.AvailableCults)
                .Include(c => c.BonusAttributes)
                .Include(c => c.BonusSkills)
                .FirstOrDefaultAsync(c => c.Id == cultureDto.Id);
            if (existingCulture is null)
                return new Result<object> { IsError = true, Error = "Culture not found" };

            _mapper.Map(cultureDto, existingCulture);

            existingCulture.AvailableCults.Clear();
            foreach (var cultDto in cultureDto.AvailableCults)
            {
                var existingCult = await _context.Cults
                    .FirstOrDefaultAsync(s => s.Id == cultDto.Id);
                if (existingCult is null)
                    return new Result<object> { IsError = true, Error = "Cult not found" };

                existingCulture.AvailableCults.Add(existingCult);
            }

            existingCulture.BonusAttributes.Clear();
            foreach (var attributeDto in cultureDto.BonusAttributes)
            {
                var existingAttribute = await _context.Attributes
                    .FirstOrDefaultAsync(s => s.Id == attributeDto.Id);
                if (existingAttribute is null)
                    return new Result<object> { IsError = true, Error = "Attribute not found" };

                existingCulture.BonusAttributes.Add(existingAttribute);
            }

            existingCulture.BonusSkills.Clear();
            foreach (var skillDto in cultureDto.BonusSkills)
            {
                var existingSkill = await _context.Skills
                    .FirstOrDefaultAsync(s => s.Id == skillDto.Id);
                if (existingSkill is null)
                    return new Result<object> { IsError = true, Error = "Skill not found" };

                existingCulture.BonusSkills.Add(existingSkill);
            }

            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> SetCultureLogoAsync(Guid cultureId, IFormFile file)
    {
        try
        {
            var culture = await _context.Cultures.FindAsync(cultureId);
            if (culture is null)
                return new Result<object> { IsError = true, Error = "Culture not found" };

            if (file.Length == 0)
                return new Result<object> { IsError = true, Error = "No file provided" };
            if (file.Length > MaxImageSizeBytes)
                return new Result<object> { IsError = true, Error = "File too large (max 2 MB)" };
            if (!string.Equals(Path.GetExtension(file.FileName), ".png", StringComparison.OrdinalIgnoreCase))
                return new Result<object> { IsError = true, Error = "Only PNG images are allowed" };

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var resized = ImageProcessing.ResizeContainPng(ms.ToArray(), RequiredImageWidth, RequiredImageHeight, out var imgError);
            if (resized is null)
                return new Result<object> { IsError = true, Error = imgError ?? "An error occurred while processing the image" };

            Directory.CreateDirectory(_cultureImagesFolder);
            var fileName = $"{cultureId}.png";
            var fullPath = Path.Combine(_cultureImagesFolder, fileName);

            foreach (var old in Directory.GetFiles(_cultureImagesFolder, $"{cultureId}.*"))
                File.Delete(old);

            await File.WriteAllBytesAsync(fullPath, resized);

            culture.LogoName = fileName;
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> RemoveCultureLogoAsync(Guid cultureId)
    {
        try
        {
            var culture = await _context.Cultures.FindAsync(cultureId);
            if (culture is null)
                return new Result<object> { IsError = true, Error = "Culture not found" };

            if (culture.LogoName is not null)
            {
                try
                {
                    var fullPath = Path.Combine(_cultureImagesFolder, culture.LogoName);
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }
                catch { /* Don't break everything if the file is already missing. */ }
            }

            culture.LogoName = null;
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> DeleteCultureAsync(Guid id)
    {
        try
        {
            var culture = await _context.Cultures
                .Include(c => c.AvailableCults)
                .Include(c => c.BonusAttributes)
                .Include(c => c.BonusSkills)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (culture is null)
                return new Result<object> { IsError = true, Error = "Culture not found" };

            if (culture.LogoName is not null)
            {
                try
                {
                    var fullPath = Path.Combine(_cultureImagesFolder, culture.LogoName);
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }
                catch { /* Ignore file system errors during culture deletion. */ }
            }

            _context.Cultures.Remove(culture);
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }
}