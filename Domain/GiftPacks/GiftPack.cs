namespace Domain.GiftPacks;

public class GiftPack
{
    public GiftPackId Id { get; }
    public string ReceivingFamily { get; private set; }
    public DateTime DeliveringAt { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }

    private GiftPack(GiftPackId id, string receivingFamily, DateTime deliveringAt, DateTime createdAt)
    {
        Id = id;
        ReceivingFamily = receivingFamily;
        DeliveringAt = EnsureUtc(deliveringAt);
        CreatedAt = createdAt;
    }

    public static GiftPack New(GiftPackId id, string receivingFamily, DateTime deliveringAt)
        => new(id, receivingFamily, deliveringAt, DateTime.UtcNow);

    public void UpdateDetails(string receivingFamily, DateTime deliveringAt)
    {
        ReceivingFamily = receivingFamily;
        DeliveringAt = EnsureUtc(deliveringAt);
        UpdatedAt = DateTime.UtcNow;
    }

    private static DateTime EnsureUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
        _ => value
    };
}
