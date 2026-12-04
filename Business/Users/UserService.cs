using AutoMapper;
using DataAccessLayer;
using Degenesis.Shared.DTOs;
using Degenesis.Shared.DTOs.Users;
using Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Business.Users;
public interface IUserService
{
    Task<Result<object>> RegisterAsync(UserCreateDto userCreateDto);
    Task<Result<string>> LoginAsync(UserLoginDto userLoginDto);
    Task<Result<AccountDisplayDto>> GetAccountAsync(string userName);
    Task<Result<List<UserDtoForAdmin>>> GetUsersForAdminAsync();
    Task<Result<object>> UpdateRolesForAdminAsync(string userName, IReadOnlyCollection<string> roleNames);
    Task<Result<object>> DeleteUserForAdminAsync(string userName);
    Task<Result<string>> UpdateGameMasterRoleAsync(Guid userId, bool isGameMaster);
    Task<Result<object>> UpdateUserNameAsync(UpdateUserNameDto dto);
    Task<Result<object>> UpdateEmailAsync(UpdateEmailDto dto);
    Task<Result<object>> UpdatePasswordAsync(UpdatePasswordDto dto);
}

public class UserService(UserManager<ApplicationUser> userManager, IMapper mapper, IConfiguration configuration, ApplicationDbContext context) : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IMapper _mapper = mapper;
    private readonly IConfiguration _configuration = configuration;
    private readonly ApplicationDbContext _context = context;

    public async Task<Result<object>> RegisterAsync(UserCreateDto userCreateDto)
    {
        try
        {
            // Check if the user already exists
            var existingUser = await _userManager.FindByNameAsync(userCreateDto.UserName);
            if (existingUser != null)
                return new Result<object> { IsError = true, Error = "This name is already taken" };

            // Check if the email is already registered
            var existingEmailUser = await _userManager.FindByEmailAsync(userCreateDto.Email);
            if (existingEmailUser != null)
                return new Result<object> { IsError = true, Error = "This email address is already taken" };

            var user = _mapper.Map<ApplicationUser>(userCreateDto);
            var createResult = await _userManager.CreateAsync(user, userCreateDto.Password);
            if (!createResult.Succeeded)
                return new Result<object> { IsError = true, Error = string.Join("; ", createResult.Errors.Select(error => error.Description)) };

            var roleResult = await _userManager.AddToRoleAsync(user, Role.Player);
            if (!roleResult.Succeeded)
                return new Result<object> { IsError = true, Error = string.Join("; ", roleResult.Errors.Select(error => error.Description)) };

            return new Result<object> { Value = null };
        }
        catch(Exception)
        {
            return new Result<object> { IsError = true, Error = "An error occurred" };
        }

    }

    public async Task<Result<string>> LoginAsync(UserLoginDto userLoginDto)
    {
        try
        {
            var user = await _userManager.FindByNameAsync(userLoginDto.UserName);
            if (user == null)
                return new Result<string> { IsError = true, Error = "This user does not exist" };
            if (!await _userManager.CheckPasswordAsync(user, userLoginDto.Password))
                return new Result<string> { IsError = true, Error = "Invalid password" };

            return await CreateTokenAsync(user);
        }
        catch(Exception)
        {
            return new Result<string> { IsError = true, Error = "An error occurred" };
        }
    }

    public async Task<Result<AccountDisplayDto>> GetAccountAsync(string userName)
    {
        try
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user is null)
                return new Result<AccountDisplayDto> { IsError = true, Error = "User not found" };

            return new Result<AccountDisplayDto>
            {
                Value = new AccountDisplayDto { UserName = user.UserName!, Email = user.Email! }
            };
        }
        catch (Exception)
        {
            return new Result<AccountDisplayDto> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<List<UserDtoForAdmin>>> GetUsersForAdminAsync()
    {
        try
        {
            var users = await _userManager.Users.ToListAsync();
            var userDtos = new List<UserDtoForAdmin>(users.Count);

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userDtos.Add(new UserDtoForAdmin
                {
                    UserName = user.UserName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    Role = string.Join(", ", roles)
                });
            }

            return new Result<List<UserDtoForAdmin>> { Value = userDtos };
        }
        catch (Exception)
        {
            return new Result<List<UserDtoForAdmin>> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateRolesForAdminAsync(string userName, IReadOnlyCollection<string> roleNames)
    {
        var validRoles = new HashSet<string>(StringComparer.Ordinal)
        {
            Role.Admin,
            Role.GameMaster,
            Role.Player
        };
        var selectedRoles = roleNames.ToHashSet(StringComparer.Ordinal);
        if (selectedRoles.Count == 0 || selectedRoles.Count != roleNames.Count || selectedRoles.Any(role => !validRoles.Contains(role)))
            return new Result<object> { IsError = true, Error = "Select at least one valid role." };

        var user = await _userManager.FindByNameAsync(userName);
        if (user is null)
            return new Result<object> { IsError = true, Error = "User not found" };

        var currentRoles = await _userManager.GetRolesAsync(user);
        var rolesToAdd = selectedRoles.Except(currentRoles, StringComparer.Ordinal).ToArray();
        if (rolesToAdd.Length > 0)
        {
            var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
            if (!addResult.Succeeded)
                return new Result<object> { IsError = true, Error = string.Join("; ", addResult.Errors.Select(error => error.Description)) };
        }

        var rolesToRemove = currentRoles.Except(selectedRoles, StringComparer.Ordinal).ToArray();
        if (rolesToRemove.Length > 0)
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
            if (!removeResult.Succeeded)
                return new Result<object> { IsError = true, Error = string.Join("; ", removeResult.Errors.Select(error => error.Description)) };
        }

        return new Result<object> { Value = null };
    }

    public async Task<Result<object>> DeleteUserForAdminAsync(string userName)
    {
        var user = await _userManager.FindByNameAsync(userName);
        if (user is null)
            return new Result<object> { IsError = true, Error = "User not found" };

        await using var transaction = await _context.Database.BeginTransactionAsync();
        await _context.CharacterAttributes
            .IgnoreQueryFilters()
            .Where(characterAttribute => characterAttribute.Character.IdApplicationUser == user.Id)
            .ExecuteDeleteAsync();

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            return new Result<object> { IsError = true, Error = string.Join("; ", result.Errors.Select(error => error.Description)) };
        }

        await transaction.CommitAsync();
        return new Result<object> { Value = null };
    }

    public async Task<Result<string>> UpdateGameMasterRoleAsync(Guid userId, bool isGameMaster)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return new Result<string> { IsError = true, Error = "User not found" };

        var hasGameMasterRole = await _userManager.IsInRoleAsync(user, Role.GameMaster);
        if (hasGameMasterRole != isGameMaster)
        {
            var result = isGameMaster
                ? await _userManager.AddToRoleAsync(user, Role.GameMaster)
                : await _userManager.RemoveFromRoleAsync(user, Role.GameMaster);

            if (!result.Succeeded)
                return new Result<string> { IsError = true, Error = string.Join("; ", result.Errors.Select(error => error.Description)) };
        }

        return await CreateTokenAsync(user);
    }

    public async Task<Result<object>> UpdateUserNameAsync(UpdateUserNameDto dto)
    {
        try
        {
            var user = await _userManager.FindByNameAsync(dto.CurrentUserName);
            if (user is null)
                return new Result<object> { IsError = true, Error = "User not found" };

            var existing = await _userManager.FindByNameAsync(dto.NewUserName);
            if (existing is not null)
                return new Result<object> { IsError = true, Error = "This name is already taken" };

            var result = await _userManager.SetUserNameAsync(user, dto.NewUserName);
            if (!result.Succeeded)
                return new Result<object> { IsError = true, Error = result.Errors.First().Description };

            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdateEmailAsync(UpdateEmailDto dto)
    {
        try
        {
            var user = await _userManager.FindByNameAsync(dto.UserName);
            if (user is null)
                return new Result<object> { IsError = true, Error = "User not found" };

            var result = await _userManager.SetEmailAsync(user, dto.NewEmail);
            if (!result.Succeeded)
                return new Result<object> { IsError = true, Error = result.Errors.First().Description };

            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    public async Task<Result<object>> UpdatePasswordAsync(UpdatePasswordDto dto)
    {
        try
        {
            var user = await _userManager.FindByNameAsync(dto.UserName);
            if (user is null)
                return new Result<object> { IsError = true, Error = "User not found" };

            // Verify the current password before allowing the change
            var passwordOk = await _userManager.CheckPasswordAsync(user, dto.CurrentPassword);
            if (!passwordOk)
                return new Result<object> { IsError = true, Error = "Current password is incorrect" };

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                return new Result<object> { IsError = true, Error = result.Errors.First().Description };

            return new Result<object> { Value = null };
        }
        catch (Exception)
        {
            return new Result<object> { IsError = true, Error = "A server error occurred" };
        }
    }

    private async Task<Result<string>> CreateTokenAsync(ApplicationUser user)
    {
        var keyConfig = _configuration["Jwt:Key"];
        if (keyConfig is null)
            return new Result<string> { IsError = true, Error = "JWT key is not configured" };

        var key = Encoding.UTF8.GetBytes(keyConfig);
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.NameIdentifier, user.Id.ToString())
        };
        var userRoles = await _userManager.GetRolesAsync(user);
        claims.AddRange(userRoles.Select(role => new Claim(ClaimTypes.Role, role)));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return new Result<string> { Value = tokenHandler.WriteToken(token) };
    }
}