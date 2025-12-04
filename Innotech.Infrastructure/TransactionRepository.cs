using Innotech.Application;
using Innotech.Domain;
using Microsoft.EntityFrameworkCore;

namespace Innotech.Infrastructure;

public sealed class TransactionRepository : ITransactionRepository
{
    private readonly ApplicationDbContext _context;

    public TransactionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<Transaction>> GetByFilterAsync(
        IReadOnlyCollection<Guid> atmIds,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Transactions
            .Include(t => t.Atm)
            .AsQueryable();

        if (atmIds.Count != 0)
        {
            query = query.Where(t => atmIds.Contains(t.Atm.Id));
        }

        query = query.Where(t => t.OperationDate >= startDate && t.OperationDate <= endDate);

        return await query
            .OrderByDescending(t => t.OperationDate)
            .ToListAsync(cancellationToken);
    }
}