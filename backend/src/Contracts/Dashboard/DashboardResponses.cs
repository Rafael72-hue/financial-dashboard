namespace backend.Contracts.Dashboard;

public sealed record DashboardPeriodResponse(DateOnly From, DateOnly To);

public sealed record DashboardSummaryResponse(
    DashboardPeriodResponse Period,
    decimal Income,
    decimal Expenses,
    decimal Result,
    decimal SavingsRate,
    string Currency
);

public sealed record CashFlowPointResponse(
    DateOnly Period,
    decimal Income,
    decimal Expenses
);

public sealed record ExpensesByCategoryResponse(
    int CategoryId,
    string CategoryName,
    decimal Amount
);
