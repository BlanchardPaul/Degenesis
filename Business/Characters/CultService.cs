using AutoMapper;
using DataAccessLayer;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Characters.CRUD;
using Domain.Characters;
using Domain.Rooms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;

namespace Business.Characters;
public interface ICultService
{
    Task<Result<CultDto>> GetCultByIdAsync(Guid id);
    Task<Result<List<CultDto>>> GetAllCultsAsync(bool hideUniversalRule = false);
    Task<Result<object>> CreateCultAsync(CultCreateDto cultCreate);
    Task<Result<object>> UpdateCultAsync(CultDto cult);
    Task<Result<object>> SetCultImageAsync(Guid cultId, IFormFile file);
    Task<Result<object>> RemoveCultImageAsync(Guid cultId);
    Task<Result<object>> SetCultLogoAsync(Guid cultId, IFormFile file);
    Task<Result<object>> RemoveCultLogoAsync(Guid cultId);
    Task<Result<object>> DeleteCultAsync(Guid id);
}

public class CultService(ApplicationDbContext context, IMapper mapper,
    IWebHostEnvironment env) : ICultService
{
    private readonly string _cultImagesFolder = Path.Combine(env.WebRootPath!, "cult-images");
    private readonly string _cultLogosFolder = Path.Combine(env.WebRootPath!, "cult-logos");
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;

    private const int RequiredImageWidth = 1200;
    private const int RequiredImageHeight = 600;
    private const int RequiredLogoWidth = 150;
    private const int RequiredLogoHeight = 150;
    private const long MaxImageSizeBytes = 2 * 1024 * 1024;
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public async Task<Result<CultDto>> GetCultByIdAsync(Guid id)
    {
        try
        {
            var cult = await _context.Cults
                .Include(c => c.BonusSkills)
                .OrderBy(c => c.Name)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (cult is null)
                return new Result<CultDto> { IsError = true, Error = "Cult not found" };

            return new Result<CultDto> { Value = _mapper.Map<CultDto>(cult) };
        }
        catch (Exception)
        {
            return new Result<CultDto> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<List<CultDto>>> GetAllCultsAsync(bool hideUniversalRule = false)
    {
        try
        {
            var query = _context.Cults
                .Include(c => c.BonusSkills)
                .OrderBy(c => c.Name)
                .AsQueryable();
            if (_context.IsGmDashboard && hideUniversalRule) query = query.Where(c => c.IdGm == _context.CurrentUserId);
            var cults = await query.ToListAsync();
            return new Result<List<CultDto>> { Value = _mapper.Map<List<CultDto>>(cults) };
        }
        catch (Exception)
        {
            return new Result<List<CultDto>> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> CreateCultAsync(CultCreateDto cultCreate)
    {
        try
        {
            var cult = _mapper.Map<Cult>(cultCreate);

            foreach (var skillDto in cultCreate.BonusSkills)
            {
                var existingSkill = await _context.Skills.FindAsync(skillDto.Id);
                if (existingSkill is null)
                    return new Result<object> { IsError = true, Error = "Skill not found" };
                cult.BonusSkills.Add(existingSkill);
            }

            // Propagate to existing rooms for the playergroup relationships
            var roomIds = await _context.Rooms.Where(r => r.UserRooms.Any(ur =>
                ur.IsGM && ur.IdApplicationUser == _context.CurrentUserId))
                .Select(r => r.Id)
                .ToListAsync();
            _context.RoomCultRelationships.AddRange(roomIds.Select(roomId => new RoomCultRelationship
            {
                IdCult = cult.Id,
                Cult = cult,
                IdRoom = roomId,
                IsDiscovered = false,
                Relationship = 0
            }));

            _context.Cults.Add(cult);
            await _context.SaveChangesAsync();

            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }

    }

    public async Task<Result<object>> UpdateCultAsync(CultDto cultDto)
    {
        try
        {
            var existingCult = await _context.Cults
                .Include(c => c.BonusSkills)
                .FirstOrDefaultAsync(c => c.Id == cultDto.Id);
            if (existingCult is null)
                return new Result<object> { IsError = true, Error = "Cult not found" };

            _mapper.Map(cultDto, existingCult);

            existingCult.BonusSkills.Clear();
            foreach (var skillDto in cultDto.BonusSkills)
            {
                var skill = await _context.Skills
                    .FirstOrDefaultAsync(s => s.Id == skillDto.Id);
                if (skill is null)
                    return new Result<object> { IsError = true, Error = "Skill not found" };

                existingCult.BonusSkills.Add(skill);
            }

            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
        
    }

    public async Task<Result<object>> SetCultImageAsync(Guid cultId, IFormFile file)
    {
        try
        {
            var cult = await _context.Cults.FindAsync(cultId);
            if (cult is null)
                return new Result<object> { IsError = true, Error = "Cult not found" };

            if (file.Length == 0)
                return new Result<object> { IsError = true, Error = "No file provided" };
            if (file.Length > MaxImageSizeBytes)
                return new Result<object> { IsError = true, Error = "File too large (max 2 MB)" };

            // Check file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(extension))
                return new Result<object> { IsError = true, Error = "Only JPG, PNG or WEBP allowed" };

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var resized = ImageProcessing.ResizeCover(ms.ToArray(), RequiredImageWidth, RequiredImageHeight, out var imgError);
            if (resized is null)
                return new Result<object> { IsError = true, Error = imgError ?? "An error occurred while processing the image" };

            Directory.CreateDirectory(_cultImagesFolder);
            var fileName = $"{cultId}.jpg";
            var fullPath = Path.Combine(_cultImagesFolder, fileName);

            foreach (var old in Directory.GetFiles(_cultImagesFolder, $"{cultId}.*"))
                File.Delete(old);

            await File.WriteAllBytesAsync(fullPath, resized);

            cult.ImageName = fileName;
            await _context.SaveChangesAsync();

            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> SetCultLogoAsync(Guid cultId, IFormFile file)
    {
        try
        {
            var cult = await _context.Cults.FindAsync(cultId);
            if (cult is null)
                return new Result<object> { IsError = true, Error = "Cult not found" };

            if (file.Length == 0)
                return new Result<object> { IsError = true, Error = "No logo provided" };
            if (file.Length > MaxImageSizeBytes)
                return new Result<object> { IsError = true, Error = "Logo too large (max 2 MB)" };
            if (!string.Equals(Path.GetExtension(file.FileName), ".png", StringComparison.OrdinalIgnoreCase))
                return new Result<object> { IsError = true, Error = "Only PNG logos are allowed" };

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var resized = ImageProcessing.ResizeContainPng(ms.ToArray(), RequiredLogoWidth, RequiredLogoHeight, out var imgError);
            if (resized is null)
                return new Result<object> { IsError = true, Error = imgError ?? "An error occurred while processing the logo" };

            Directory.CreateDirectory(_cultLogosFolder);
            var fileName = $"{cultId}.png";
            var fullPath = Path.Combine(_cultLogosFolder, fileName);

            foreach (var old in Directory.GetFiles(_cultLogosFolder, $"{cultId}.*"))
                File.Delete(old);

            await File.WriteAllBytesAsync(fullPath, resized);

            cult.LogoName = fileName;
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> RemoveCultLogoAsync(Guid cultId)
    {
        try
        {
            var cult = await _context.Cults.FindAsync(cultId);
            if (cult is null)
                return new Result<object> { IsError = true, Error = "Cult not found" };

            if (cult.LogoName is not null)
            {
                try
                {
                    var fullPath = Path.Combine(_cultLogosFolder, cult.LogoName);
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }
                catch { /* Don't break everything if the logo is already missing. */ }
            }

            cult.LogoName = null;
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> RemoveCultImageAsync(Guid cultId)
    {
        try
        {
            var cult = await _context.Cults.FindAsync(cultId);
            if (cult is null)
                return new Result<object> { IsError = true, Error = "Cult not found" };

            if (cult.ImageName is not null)
            {
                try
                {
                    var fullPath = Path.Combine(_cultImagesFolder, cult.ImageName);
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }
                catch { /* Don't break everything if file not found, if not found it's because it's already deleted */}
            }

            cult.ImageName = null;
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> DeleteCultAsync(Guid id)
    {
        try
        {
            var cult = await _context.Cults
                .Include(c => c.BonusSkills)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (cult is null)
                return new Result<object> { IsError = true, Error = "Cult not found" };

            if (cult.ImageName is not null)
            {
                try
                {
                    var fullPath = Path.Combine(_cultImagesFolder, cult.ImageName);
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }
                catch { /* ignore file system errors */ }
            }

            if (cult.LogoName is not null)
            {
                try
                {
                    var fullPath = Path.Combine(_cultLogosFolder, cult.LogoName);
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }
                catch { /* Ignore file system errors during cult deletion. */ }
            }

            _context.Cults.Remove(cult);
            await _context.SaveChangesAsync();
            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

}
