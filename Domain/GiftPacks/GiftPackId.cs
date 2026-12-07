namespace Domain.GiftPacks;

public record GiftPackId(Guid Value)
{
    public static GiftPackId Empty() => new(Guid.Empty);
    public static GiftPackId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
