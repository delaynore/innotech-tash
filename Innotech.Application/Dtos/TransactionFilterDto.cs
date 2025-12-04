namespace Innotech.Application.Dtos;

public record TransactionFilterDto(
    IReadOnlyCollection<Guid>? AtmIds,
    DateTime StartDate,
    DateTime EndDate);