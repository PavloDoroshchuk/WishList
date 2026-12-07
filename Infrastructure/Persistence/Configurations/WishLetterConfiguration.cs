using Domain.Wishes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class WishLetterConfiguration : IEntityTypeConfiguration<WishLetter>
{
    public void Configure(EntityTypeBuilder<WishLetter> builder)
    {
        builder.ToTable("wish_letters");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id)
            .HasConversion(id => id.Value, value => new WishLetterId(value))
            .ValueGeneratedNever();

        builder.Property(l => l.WishId)
            .HasConversion(id => id.Value, value => new WishId(value))
            .IsRequired();

        builder.Property(l => l.OriginalName)
            .IsRequired();

        builder.Ignore(l => l.StoragePath);
    }
}
