using Domain.GiftPacks;
using Domain.Wishes;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class WishListDbContext(DbContextOptions<WishListDbContext> options) : DbContext(options)
{
    public DbSet<Wish> Wishes => Set<Wish>();
    public DbSet<WishLetter> WishLetters => Set<WishLetter>();
    public DbSet<WishGiftPack> WishGiftPacks => Set<WishGiftPack>();
    public DbSet<GiftPack> GiftPacks => Set<GiftPack>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSnakeCaseNamingConvention();
        base.OnConfiguring(optionsBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<DateTimeUtcConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<DateTimeUtcConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WishListDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
