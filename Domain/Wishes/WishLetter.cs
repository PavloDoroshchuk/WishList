namespace Domain.Wishes;

public class WishLetter
{
    public WishLetterId Id { get; }
    public WishId WishId { get; }
    public string OriginalName { get; }

    public string StoragePath => $"{WishId}/{Id}{Path.GetExtension(OriginalName)}";

    private WishLetter(WishLetterId id, WishId wishId, string originalName)
    {
        Id = id;
        WishId = wishId;
        OriginalName = originalName;
    }

    public static WishLetter New(WishLetterId id, WishId wishId, string originalName)
        => new(id, wishId, originalName);
}