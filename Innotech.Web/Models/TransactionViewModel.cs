using Innotech.Application.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Innotech.Web.Models;

public sealed class TransactionViewModel
{
    public TransactionFilterDto Filter { get; set; } = null!;

    public IReadOnlyCollection<TransactionDto> Transactions { get; set; } = [];

    public IReadOnlyCollection<SelectListItem> AvailableAtms { get; set; } = [];

    public decimal TotalWithdrawals { get; set; }

    public decimal TotalDeposits { get; set; }

    public int TransactionCount { get; set; }
}