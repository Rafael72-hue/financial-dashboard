using backend.Contracts.Dashboard;
using backend.Interfaces;
using backend.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace backend.Services;

public sealed class DashboardService : IDashboardService
{
    public Task<DashboardSummaryResponse> GetSummaryAsync(
        Guid userId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<IReadOnlyList<CashFlowPointResponse>> GetCashFlowAsync(
        Guid userId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<IReadOnlyList<ExpensesByCategoryResponse>> GetExpensesByCategoryAsync(
        Guid userId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<IReadOnlyList<Transaction>> GetUpcomingAsync(
        Guid userId,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();
}
