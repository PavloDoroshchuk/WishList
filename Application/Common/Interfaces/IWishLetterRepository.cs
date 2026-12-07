using Domain.Wishes;

namespace Application.Common.Interfaces;

public interface IWishLetterRepository
{
    Task<WishLetter?> GetByIdAsync(WishLetterId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WishLetter>> GetByWishIdAsync(WishId wishId, CancellationToken cancellationToken = default);
    Task<WishLetter> AddAsync(WishLetter letter, CancellationToken cancellationToken = default);
    Task DeleteAsync(WishLetter letter, CancellationToken cancellationToken = default);
}
