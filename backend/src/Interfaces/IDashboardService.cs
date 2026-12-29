using backend.Contracts.Dashboard;
using backend.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace backend.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryResponse> GetSummaryAsync(
        Guid userId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken
    );

    Task<IReadOnlyList<CashFlowPointResponse>> GetCashFlowAsync(
        Guid userId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken
    );

    Task<IReadOnlyList<ExpensesByCategoryResponse>> GetExpensesByCategoryAsync(
        Guid userId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken
    );

    Task<IReadOnlyList<Transaction>> GetUpcomingAsync(
        Guid userId,
        CancellationToken cancellationToken
    );
}
