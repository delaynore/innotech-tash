using Innotech.Application;
using Innotech.Application.Dtos;
using Innotech.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Innotech.Web.Controllers;

public class TransactionsController : Controller
{
    private readonly ITransactionService _transactionService;
    private readonly IAtmRepository _atmRepository;

    public TransactionsController(
        ITransactionService transactionService,
        IAtmRepository atmRepository)
    {
        _transactionService = transactionService;
        _atmRepository = atmRepository;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new TransactionViewModel
        {
            Filter = new TransactionFilterDto([],
                DateTime.UtcNow.AddYears(-2),
                DateTime.UtcNow),
            AvailableAtms = await GetAtmSelectListAsync()
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Index(TransactionViewModel model, CancellationToken cancellationToken)
    {
        model.Transactions = await _transactionService.GetFilteredTransactionsAsync(model.Filter, cancellationToken);
        model.AvailableAtms = await GetAtmSelectListAsync();

        model.TransactionCount = model.Transactions.Count;
        model.TotalWithdrawals = model.Transactions
            .Where(t => t.Type == "Снятие")
            .Sum(t => t.Amount);
        model.TotalDeposits = model.Transactions
            .Where(t => t.Type == "Внесение")
            .Sum(t => t.Amount);

        return View(model);
    }

    private async Task<List<SelectListItem>> GetAtmSelectListAsync()
    {
        var atms = await _atmRepository.GetAllAsync();
        return atms.Select(a => new SelectListItem
        {
            Value = a.Id.ToString(),
            Text = $"#{a.Id} - {a.Address}"
        }).ToList();
    }
}