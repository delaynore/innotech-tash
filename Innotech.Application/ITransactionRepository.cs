using Innotech.Domain;

namespace Innotech.Application;

public interface ITransactionRepository
{
    Task<IReadOnlyCollection<Transaction>> GetByFilterAsync(
        IReadOnlyCollection<Guid> atmIds,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);
}