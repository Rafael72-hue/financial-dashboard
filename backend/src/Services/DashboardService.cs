using backend.Contracts.Dashboard;
using backend.Interfaces;
using backend.Models;

namespace backend.Services;

public sealed class DashboardService : IDashboardService
{
    public Task<DashboardSummaryResponse> GetSummaryAsync(
        Guid userId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException("Os cálculos do dashboard não fazem parte do CRUD básico.");

    public Task<IReadOnlyList<CashFlowPointResponse>> GetCashFlowAsync(
        Guid userId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException("Os cálculos do dashboard não fazem parte do CRUD básico.");

    public Task<IReadOnlyList<ExpensesByCategoryResponse>> GetExpensesByCategoryAsync(
        Guid userId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException("Os cálculos do dashboard não fazem parte do CRUD básico.");

    public Task<IReadOnlyList<Transaction>> GetUpcomingAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        throw new NotSupportedException("A seleção de movimentações futuras não faz parte do CRUD básico.");
}
