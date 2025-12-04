using Innotech.Application;
using Innotech.Domain;
using Microsoft.EntityFrameworkCore;

namespace Innotech.Infrastructure;

public sealed class AtmRepository : IAtmRepository
{
    private readonly ApplicationDbContext _context;

    public AtmRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<Atm>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Atms
            .OrderBy(a => a.Address)
            .ToListAsync(cancellationToken: cancellationToken);
    }

    public async Task<Atm?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Atms.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}