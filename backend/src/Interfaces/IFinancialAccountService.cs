using backend.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace backend.Interfaces;

public interface IFinancialAccountService
{
    Task<IReadOnlyList<FinancialAccount>> GetAllAccountsByUserAsync(
        Guid userId,
        CancellationToken cancellationToken
    );

    Task<FinancialAccount?> GetAccountByIdAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    );

    Task<FinancialAccount> CreateAccountAsync(
        Guid userId,
        FinancialAccount account,
        CancellationToken cancellationToken
    );

    Task<FinancialAccount?> UpdateAccountAsync(
        Guid userId,
        int id,
        FinancialAccount account,
        CancellationToken cancellationToken
    );

    Task<bool> DeactivateAccountAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    );
}
