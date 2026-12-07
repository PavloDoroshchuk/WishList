using Domain.Wishes;

namespace Application.Common.Interfaces;

public interface IWishRepository
{
    Task<Wish?> GetByIdAsync(WishId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Wish>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Wish> AddAsync(Wish wish, CancellationToken cancellationToken = default);
    Task<Wish> UpdateAsync(Wish wish, CancellationToken cancellationToken = default);
    Task DeleteAsync(Wish wish, CancellationToken cancellationToken = default);
}
