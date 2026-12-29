using backend.Interfaces;
using backend.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace backend.Services;

public sealed class FinancialAccountService : IFinancialAccountService
{
    public Task<IReadOnlyList<FinancialAccount>> GetAllAccountsByUserAsync(
        Guid userId,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<FinancialAccount?> GetAccountByIdAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<FinancialAccount> CreateAccountAsync(
        Guid userId,
        FinancialAccount account,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<FinancialAccount?> UpdateAccountAsync(
        Guid userId,
        int id,
        FinancialAccount account,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<bool> DeactivateAccountAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();
}
