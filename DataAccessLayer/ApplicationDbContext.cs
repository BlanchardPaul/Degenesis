using Domain._Artifacts;
using Domain.Burns;
using Domain.Characters;
using Domain.Characters.Inventory;
using Domain.Equipments;
using Domain.NPCs;
using Domain.Protections;
using Domain.Rooms;
using Domain.Users;
using Domain.Vehicles;
using Domain.Weapons;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.AspNetCore.Http;
using System.Linq.Expressions;
using System.Security.Claims;

namespace DataAccessLayer;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor) : IdentityDbContext<ApplicationUser, Role, Guid>(options)
{
    private Guid? CurrentUserId => Guid.TryParse(httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ? userId : null;
    private Guid? CurrentRoomId => Guid.TryParse(httpContextAccessor.HttpContext?.Request.Query["roomId"], out var roomId) ? roomId : null;
    private bool IsAdmin => httpContextAccessor.HttpContext?.User.IsInRole(Role.Admin) == true;
    private bool IsGameMaster => httpContextAccessor.HttpContext?.User.IsInRole(Role.GameMaster) == true;
    private bool IsGmDashboard => string.Equals(
        httpContextAccessor.HttpContext?.Request.Headers["X-Dashboard-Context"],
        "gm",
        StringComparison.OrdinalIgnoreCase);
    private bool IsOwnedRuleTableRequest => bool.TryParse(
        httpContextAccessor.HttpContext?.Request.Query["ownedByCurrentGm"],
        out var ownedOnly)
        && ownedOnly
        && (IsGameMaster || IsAdmin && IsGmDashboard);
    public Guid? RequestedRoomId => CurrentRoomId;

    public Task<bool> IsCurrentUserMemberOfRoomAsync(Guid roomId)
    {
        return CurrentUserId is Guid userId
            ? UserRooms.AnyAsync(member => member.IdRoom == roomId && member.IdApplicationUser == userId && member.InvitationAccepted)
            : Task.FromResult(false);
    }

    public DbSet<Artifact> Artifacts { get; set; } = null!;
    public DbSet<CAttribute> Attributes { get; set; } = null!;
    public DbSet<Background> Backgrounds { get; set; } = null!;
    public DbSet<BaseNPC> BaseNPCs { get; set; }
    public DbSet<BaseNPCAttribute> BaseNPCAttributes { get; set; }
    public DbSet<BaseNPCSkill> BaseNPCSkills { get; set; }
    public DbSet<Burn> Burns { get; set; } = null!;
    public DbSet<Character> Characters { get; set; } = null!;
    public DbSet<CharacterArtifact> CharacterArtifacts { get; set; } = null!;
    public DbSet<CharacterAttribute> CharacterAttributes { get; set; } = null!;
    public DbSet<CharacterBurn> CharacterBurns { get; set; } = null!;
    public DbSet<CharacterBackground> CharacterBackgrounds { get; set; } = null!;
    public DbSet<CharacterEquipment> CharacterEquipments { get; set; } = null!;
    public DbSet<CharacterPotential> CharacterPotentials { get; set; } = null!;
    public DbSet<CharacterProtection> CharacterProtections { get; set; } = null!;
    public DbSet<CharacterSavedDiceRoll> CharacterSavedDiceRolls { get; set; } = null!;
    public DbSet<CharacterSkill> CharacterSkills { get; set; } = null!;
    public DbSet<CharacterVehicle> CharacterVehicles { get; set; } = null!;
    public DbSet<CharacterWeapon> CharacterWeapons { get; set; } = null!;
    public DbSet<Concept> Concepts { get; set; } = null!;
    public DbSet<Cult> Cults { get; set; } = null!;
    public DbSet<Culture> Cultures { get; set; } = null!;
    public DbSet<Equipment> Equipments { get; set; } = null!;
    public DbSet<EquipmentType> EquipmentTypes { get; set; } = null!;
    public DbSet<NPC> NPCs { get; set; } = null!;
    public DbSet<NPCAttribute> NPCAttributes { get; set; } = null!;
    public DbSet<NPCSkill> NPCSkills { get; set; } = null!;
    public DbSet<Potential> Potentials { get; set; } = null!;
    public DbSet<PotentialPrerequisite> PotentialPrerequisites { get; set; } = null!;
    public DbSet<Protection> Protections { get; set; } = null!;
    public DbSet<Rank> Ranks { get; set; } = null!;
    public DbSet<RankPrerequisite> RankPrerequisites { get; set; } = null!;
    public DbSet<Room> Rooms { get; set; } = null!;
    public DbSet<RoomMap> RoomMaps { get; set; } = null!;
    public DbSet<RoomMapToken> RoomMapTokens { get; set; } = null!;
    public DbSet<RoomChatMessage> RoomChatMessages { get; set; } = null!;
    public DbSet<RoomCultRelationship> RoomCultRelationships { get; set; } = null!;
    public DbSet<Skill> Skills { get; set; } = null!;
    public DbSet<UserRoom> UserRooms { get; set; } = null!;
    public DbSet<Vehicle> Vehicles { get; set; } = null!;
    public DbSet<VehicleType> VehicleTypes { get; set; } = null!;
    public DbSet<Weapon> Weapons { get; set; } = null!;
    public DbSet<WeaponType> WeaponTypes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);

        ConfigureRuleOwnership<Artifact>(builder);
        ConfigureRuleOwnership<Burn>(builder);
        ConfigureRuleOwnership<CAttribute>(builder);
        ConfigureRuleOwnership<Background>(builder);
        ConfigureRuleOwnership<Concept>(builder);
        ConfigureRuleOwnership<Cult>(builder);
        ConfigureRuleOwnership<Culture>(builder);
        ConfigureRuleOwnership<Potential>(builder);
        ConfigureRuleOwnership<PotentialPrerequisite>(builder);
        ConfigureRuleOwnership<Rank>(builder);
        ConfigureRuleOwnership<RankPrerequisite>(builder);
        ConfigureRuleOwnership<RankPrerequisiteGroup>(builder);
        ConfigureRuleOwnership<Skill>(builder);
        ConfigureRuleOwnership<Equipment>(builder);
        ConfigureRuleOwnership<EquipmentType>(builder);
        ConfigureRuleOwnership<BaseNPC>(builder);
        ConfigureRuleOwnership<Protection>(builder);
        ConfigureRuleOwnership<Vehicle>(builder);
        ConfigureRuleOwnership<VehicleType>(builder);
        ConfigureRuleOwnership<Weapon>(builder);
        ConfigureRuleOwnership<WeaponType>(builder);

        ConfigureRuleVisibility<Character>(builder, character => character.Concept.IdGm);
        ConfigureRuleVisibility<CharacterAttribute>(builder, link => link.Attribute.IdGm, link => link.Character.Concept.IdGm);
        ConfigureRuleVisibility<CharacterBackground>(builder, link => link.Background.IdGm, link => link.Character.Concept.IdGm);
        ConfigureRuleVisibility<CharacterPotential>(builder, link => link.Potential.IdGm, link => link.Character.Concept.IdGm);
        ConfigureRuleVisibility<CharacterSkill>(builder, link => link.Skill.IdGm, link => link.Character.Concept.IdGm);
        ConfigureRuleVisibility<CharacterSavedDiceRoll>(builder, link => link.Attribute.IdGm, link => link.Skill.IdGm, link => link.Character.Concept.IdGm);
        ConfigureRuleVisibility<ConceptSkill>(builder, link => link.Concept.IdGm, link => link.Skill.IdGm);
        ConfigureRuleVisibility<CharacterArtifact>(builder, link => link.Artifact.IdGm, link => link.Character.Concept.IdGm);
        ConfigureRuleVisibility<CharacterBurn>(builder, link => link.Burn.IdGm, link => link.Character.Concept.IdGm);
        ConfigureRuleVisibility<CharacterEquipment>(builder, link => link.Equipment.IdGm, link => link.Character.Concept.IdGm);
        ConfigureRuleVisibility<CharacterProtection>(builder, link => link.Protection.IdGm, link => link.Character.Concept.IdGm);
        ConfigureRuleVisibility<CharacterVehicle>(builder, link => link.Vehicle.IdGm, link => link.Character.Concept.IdGm);
        ConfigureRuleVisibility<CharacterWeapon>(builder, link => link.Weapon.IdGm, link => link.Character.Concept.IdGm);
        ConfigureRuleVisibility<BaseNPCAttribute>(builder, link => link.Attribute.IdGm, link => link.BaseNPC.IdGm);
        ConfigureRuleVisibility<BaseNPCSkill>(builder, link => link.Skill.IdGm, link => link.BaseNPC.IdGm);
        ConfigureRuleVisibility<NPCAttribute>(builder, link => link.Attribute.IdGm);
        ConfigureRuleVisibility<NPCSkill>(builder, link => link.Skill.IdGm);
        ConfigureRuleVisibility<RoomCultRelationship>(builder, relationship => relationship.Cult.IdGm);

        // Set precision for decimal properties
        IEnumerable<IMutableProperty> decimalProperties = builder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?));
        foreach (var property in decimalProperties)
        {
            property.SetPrecision(19);
            property.SetScale(4);
        }
    }

    private void ConfigureRuleOwnership<TEntity>(ModelBuilder builder) where TEntity : class, IGmOwnedRule
    {
        builder.Entity<TEntity>()
            .HasIndex(entity => entity.IdGm);
        ConfigureRuleVisibility<TEntity>(builder, entity => entity.IdGm);
    }

    private void ConfigureRuleVisibility<TEntity>(ModelBuilder builder, params Expression<Func<TEntity, Guid?>>[] ownerSelectors)
        where TEntity : class
    {
        var entityParameter = Expression.Parameter(typeof(TEntity), "entity");
        Expression? filterBody = null;

        foreach (var ownerSelector in ownerSelectors)
        {
            var ownerId = new ReplaceParameterExpressionVisitor(ownerSelector.Parameters[0], entityParameter)
                .Visit(ownerSelector.Body)!;
            var visibilityBody = CreateRuleVisibilityExpression(ownerId);
            filterBody = filterBody is null ? visibilityBody : Expression.AndAlso(filterBody, visibilityBody);
        }

        builder.Entity<TEntity>().HasQueryFilter(Expression.Lambda<Func<TEntity, bool>>(filterBody!, entityParameter));
    }

    private Expression CreateRuleVisibilityExpression(Expression ownerId)
    {
        Expression<Func<Guid?, bool>> visibility = gmId =>
            IsOwnedRuleTableRequest
                ? gmId == CurrentUserId && (IsGameMaster || IsAdmin && IsGmDashboard)
                : gmId == null
                    || (CurrentUserId != null
                        && ((gmId == CurrentUserId && (IsAdmin ? IsGmDashboard : IsGameMaster))
                            || CurrentRoomId != null
                                && UserRooms.Any(member => member.IdRoom == CurrentRoomId
                                    && member.IdApplicationUser == CurrentUserId
                                    && member.InvitationAccepted
                                    && UserRooms.Any(gm => gm.IdRoom == member.IdRoom
                                        && gm.IsGM
                                        && gm.IdApplicationUser == gmId))));

        return new ReplaceParameterExpressionVisitor(visibility.Parameters[0], ownerId).Visit(visibility.Body)!;
    }

    private sealed class ReplaceParameterExpressionVisitor(Expression source, Expression replacement) : ExpressionVisitor
    {
        public override Expression? Visit(Expression? node) => node == source ? replacement : base.Visit(node);
    }

    public override int SaveChanges()
    {
        ApplyRuleOwnership();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyRuleOwnership();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyRuleOwnership()
    {
        foreach (var entry in ChangeTracker.Entries<IGmOwnedRule>())
        {
            if (entry.State == EntityState.Added)
            {
                if (IsAdmin && IsGmDashboard && CurrentUserId is Guid adminGmId)
                    entry.Entity.IdGm = adminGmId;
                else if (IsAdmin)
                    entry.Entity.IdGm = null;
                else if (IsGameMaster && CurrentUserId is Guid gmId)
                    entry.Entity.IdGm = gmId;
                else
                    throw new UnauthorizedAccessException("Only admins and game masters may create rules.");

                continue;
            }

            if (entry.State is not (EntityState.Modified or EntityState.Deleted))
                continue;

            var originalOwnerId = entry.Property(rule => rule.IdGm).OriginalValue;
            var mayEdit = originalOwnerId is null
                ? IsAdmin && !IsGmDashboard
                : originalOwnerId == CurrentUserId
                    && (IsAdmin ? IsGmDashboard : IsGameMaster);

            if (!mayEdit)
                throw new UnauthorizedAccessException("You may only modify rules that you own.");
        }
    }
}
