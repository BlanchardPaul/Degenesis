using Domain.Characters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.EntityConfiguration.Characters;

internal sealed class RankPrerequisiteGroupConfiguration : IEntityTypeConfiguration<RankPrerequisiteGroup>
{
    public void Configure(EntityTypeBuilder<RankPrerequisiteGroup> builder)
    {
        builder.ToTable("RankPrerequisiteGroups");
        builder.HasKey(group => group.Id);
        builder.Property(group => group.Id)
            .HasDefaultValueSql("NEWID()");

        builder.HasOne(group => group.Rank)
            .WithMany(rank => rank.PrerequisiteGroups)
            .HasForeignKey(group => group.RankId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(group => group.Conditions)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "RankPrerequisiteGroupConditions",
                right => right.HasOne<RankPrerequisite>()
                    .WithMany()
                    .HasForeignKey("PrerequisiteId")
                    .OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<RankPrerequisiteGroup>()
                    .WithMany()
                    .HasForeignKey("GroupId")
                    .OnDelete(DeleteBehavior.Cascade));
    }
}
