using Domain.GiftPacks;

namespace Application.Common.Interfaces;

public interface IGiftPackRepository
{
    Task<GiftPack?> GetByIdAsync(GiftPackId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GiftPack>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GiftPack>> GetByIdsAsync(IEnumerable<GiftPackId> ids, CancellationToken cancellationToken = default);
    Task<bool> HasLinkedWishesAsync(GiftPackId id, CancellationToken cancellationToken = default);
    Task<GiftPack> AddAsync(GiftPack giftPack, CancellationToken cancellationToken = default);
    Task<GiftPack> UpdateAsync(GiftPack giftPack, CancellationToken cancellationToken = default);
    Task DeleteAsync(GiftPack giftPack, CancellationToken cancellationToken = default);
}
