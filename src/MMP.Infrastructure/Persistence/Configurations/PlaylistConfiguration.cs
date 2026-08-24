using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MMP.Domain.Entities;

namespace MMP.Infrastructure.Persistence.Configurations;


public class PlaylistConfiguration : IEntityTypeConfiguration<Playlist>
{
    public const string ItemsField = "_items";

    public void Configure(EntityTypeBuilder<Playlist> builder)
    {
        builder.ToTable("Playlists");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).HasMaxLength(Playlist.MaxNameLength).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(500);
        builder.Property(p => p.OwnerId).IsRequired();
        builder.Property(p => p.CreatedAtUtc).IsRequired();
        builder.Property(p => p.UpdatedAtUtc).IsRequired();

        builder.HasIndex(p => p.OwnerId);

        builder.HasOne<User>()
               .WithMany()
               .HasForeignKey(p => p.OwnerId)
               .OnDelete(DeleteBehavior.Cascade);

       
        builder.Ignore(p => p.Items);

        builder.HasMany<PlaylistItem>(ItemsField)
               .WithOne()
               .HasForeignKey(i => i.PlaylistId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(ItemsField).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
