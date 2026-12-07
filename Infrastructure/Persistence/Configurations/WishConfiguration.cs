using Domain.Wishes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class WishConfiguration : IEntityTypeConfiguration<Wish>
{
    public void Configure(EntityTypeBuilder<Wish> builder)
    {
        builder.ToTable("wishes");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Id)
            .HasConversion(id => id.Value, value => new WishId(value))
            .ValueGeneratedNever();

        builder.Property(w => w.Receiver)
            .IsRequired();

        builder.Property(w => w.Description)
            .IsRequired();

        builder.Property(w => w.GoodnessScore)
            .IsRequired();

        builder.Property(w => w.CreatedAt)
            .IsRequired();

        builder.Property(w => w.UpdatedAt);

        builder.OwnsOne(w => w.Attributes)
            .ToJson("attributes")
            .HasColumnType("jsonb");
        builder.Navigation(w => w.Attributes).IsRequired();

        builder.HasMany(w => w.WishGiftPacks)
            .WithOne()
            .HasForeignKey(wg => wg.WishId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(w => w.WishGiftPacks)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(w => w.Letters)
            .WithOne()
            .HasForeignKey(l => l.WishId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(w => w.Letters)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
