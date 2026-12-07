using Domain.GiftPacks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class GiftPackConfiguration : IEntityTypeConfiguration<GiftPack>
{
    public void Configure(EntityTypeBuilder<GiftPack> builder)
    {
        builder.ToTable("gift_packs");

        builder.HasKey(gp => gp.Id);

        builder.Property(gp => gp.Id)
            .HasConversion(id => id.Value, value => new GiftPackId(value))
            .ValueGeneratedNever();

        builder.Property(gp => gp.ReceivingFamily)
            .IsRequired();

        builder.Property(gp => gp.DeliveringAt)
            .IsRequired();

        builder.Property(gp => gp.CreatedAt)
            .IsRequired();

        builder.Property(gp => gp.UpdatedAt);
    }
}
