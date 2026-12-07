using Domain.GiftPacks;

namespace Domain.Wishes;

public class WishGiftPack
{
    public WishId WishId { get; }
    public GiftPackId GiftPackId { get; }

    public GiftPack? GiftPack { get; } = null;

    private WishGiftPack(WishId wishId, GiftPackId giftPackId)
    {
        WishId = wishId;
        GiftPackId = giftPackId;
    }

    internal static WishGiftPack New(WishId wishId, GiftPackId giftPackId)
        => new(wishId, giftPackId);
}