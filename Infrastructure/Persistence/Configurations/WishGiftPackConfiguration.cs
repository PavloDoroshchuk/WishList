using Domain.GiftPacks;
using Domain.Wishes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class WishGiftPackConfiguration : IEntityTypeConfiguration<WishGiftPack>
{
    public void Configure(EntityTypeBuilder<WishGiftPack> builder)
    {
        builder.ToTable("wish_gift_packs");

        builder.HasKey(wg => new { wg.WishId, wg.GiftPackId });

        builder.Property(wg => wg.WishId)
            .HasConversion(id => id.Value, value => new WishId(value))
            .ValueGeneratedNever();

        builder.Property(wg => wg.GiftPackId)
            .HasConversion(id => id.Value, value => new GiftPackId(value))
            .ValueGeneratedNever();

        builder.HasOne(wg => wg.GiftPack)
            .WithMany()
            .HasForeignKey(wg => wg.GiftPackId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
