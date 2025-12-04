using Innotech.Application.Dtos;

namespace Innotech.Application;

public interface ITransactionService
{
    Task<IReadOnlyCollection<TransactionDto>> GetFilteredTransactionsAsync(
        TransactionFilterDto filter,
        CancellationToken cancellationToken = default);
}