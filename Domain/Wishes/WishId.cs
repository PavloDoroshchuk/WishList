namespace Domain.Wishes;

public record WishId(Guid Value)
{
    public static WishId Empty() => new(Guid.Empty);
    public static WishId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}