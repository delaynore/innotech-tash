using Innotech.Domain;

namespace Innotech.Application;

public interface IAtmRepository
{
    Task<IReadOnlyCollection<Atm>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Atm?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}