namespace Domain.Wishes;

public sealed record WishAttributes(int? Age, string? City, string? ClothingSize)
{
    public static WishAttributes New(int? age = null, string? city = null, string? clothingSize = null)
        => new(age, city, clothingSize);

    public static WishAttributes Empty() => new(null, null, null);
}