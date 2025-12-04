namespace Innotech.Application.Dtos;

public record TransactionDto(Guid Id,
    DateTime OperationDate,
    string AtmAddress,
    string Type,
    decimal Amount);