using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MMP.Domain.Entities;

namespace MMP.Infrastructure.Persistence.Configurations;

public class TrackConfiguration : IEntityTypeConfiguration<Track>
{
    public void Configure(EntityTypeBuilder<Track> builder)
    {
        builder.ToTable("Tracks");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Artist).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Genre).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Album).HasMaxLength(200);
        builder.Property(t => t.DurationSeconds).IsRequired();
        builder.Property(t => t.ReleaseYear).IsRequired();

        builder.Ignore(t => t.Duration);

        builder.HasIndex(t => t.Title);
        builder.HasIndex(t => t.Artist);
        builder.HasIndex(t => t.Genre);
    }
}
