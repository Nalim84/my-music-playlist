using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MMP.Domain.Entities;

namespace MMP.Infrastructure.Persistence.Configurations;

public class PlaylistItemConfiguration : IEntityTypeConfiguration<PlaylistItem>
{
    public void Configure(EntityTypeBuilder<PlaylistItem> builder)
    {
        builder.ToTable("PlaylistItems");

        builder.HasKey(i => new { i.PlaylistId, i.TrackId });

        builder.Property(i => i.Position).IsRequired();
        builder.Property(i => i.AddedAtUtc).IsRequired();

        builder.HasOne<Track>()
               .WithMany()
               .HasForeignKey(i => i.TrackId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
