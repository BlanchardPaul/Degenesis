using Domain.Characters;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntityConfiguration.Characters;

internal sealed class RankConfiguration : IEntityTypeConfiguration<Rank>
{
    public void Configure(EntityTypeBuilder<Rank> builder)
    {
        builder.ToTable("Ranks");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
            .HasDefaultValueSql("NEWID()")
            .HasColumnOrder(1);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(r => r.Equipment)
            .HasMaxLength(200);

        builder.HasOne(r => r.Cult)
            .WithMany()
            .HasForeignKey(r => r.CultId)
            .IsRequired();

        builder.HasMany(r => r.ParentRanks)
            .WithMany(r => r.ChildRanks)
            .UsingEntity<Dictionary<string, object>>(
                "RankParentRanks",
                right => right.HasOne<Rank>()
                    .WithMany()
                    .HasForeignKey("ChildRankId")
                    .OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne<Rank>()
                    .WithMany()
                    .HasForeignKey("ParentRankId")
                    .OnDelete(DeleteBehavior.Restrict));
    }
}