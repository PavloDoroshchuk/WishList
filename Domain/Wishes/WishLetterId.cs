namespace Domain.Wishes;

public record WishLetterId(Guid Value)
{
    public static WishLetterId Empty() => new(Guid.Empty);
    public static WishLetterId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}