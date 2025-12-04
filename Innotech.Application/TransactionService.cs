using Innotech.Application.Dtos;
using Innotech.Domain;

namespace Innotech.Application;

public sealed class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;

    public TransactionService(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<IReadOnlyCollection<TransactionDto>> GetFilteredTransactionsAsync(
        TransactionFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var transactions = await _transactionRepository.GetByFilterAsync(
            filter.AtmIds ?? [],
            filter.StartDate.ToUniversalTime(),
            filter.EndDate.ToUniversalTime(),
            cancellationToken);

        return transactions.Select(t => new TransactionDto(
                t.Id,
                t.OperationDate,
                t.Atm.Address,
                t.Type == TransactionType.Withdrawal ? "Снятие" : "Внесение",
                t.Amount))
            .ToList();
    }
}