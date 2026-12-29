using backend.Interfaces;
using backend.Models;
using backend.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace backend.Services;

public sealed class FinancialAccountService(AppDbContext db) : IFinancialAccountService
{
    public async Task<IReadOnlyList<FinancialAccount>> GetAllAccountsByUserAsync(
        Guid userId,
        CancellationToken cancellationToken
    ) => await db.FinancialAccounts
        .Where(account => account.UserId == userId)
        .OrderBy(account => account.Name)
        .ToListAsync(cancellationToken);

    public async Task<FinancialAccount?> GetAccountByIdAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    ) => await db.FinancialAccounts.FirstOrDefaultAsync(
        account => account.Id == id && account.UserId == userId,
        cancellationToken);

    public async Task<FinancialAccount> CreateAccountAsync(
        Guid userId,
        FinancialAccount account,
        CancellationToken cancellationToken
    )
    {
        var newAccount = new FinancialAccount
        {
            UserId = userId,
            Name = account.Name.Trim(),
            Type = account.Type,
            CurrencyCode = account.CurrencyCode.Trim().ToUpperInvariant(),
            InitialBalance = account.InitialBalance,
            IsActive = account.IsActive,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.FinancialAccounts.Add(newAccount);
        await db.SaveChangesAsync(cancellationToken);
        return newAccount;
    }

    public async Task<FinancialAccount?> UpdateAccountAsync(
        Guid userId,
        int id,
        FinancialAccount account,
        CancellationToken cancellationToken
    )
    {
        var accountToUpdate = await db.FinancialAccounts.FirstOrDefaultAsync(
            existing => existing.Id == id && existing.UserId == userId,
            cancellationToken);

        if (accountToUpdate is null)
            return null;

        accountToUpdate.Name = account.Name.Trim();
        accountToUpdate.Type = account.Type;
        accountToUpdate.CurrencyCode = account.CurrencyCode.Trim().ToUpperInvariant();
        accountToUpdate.InitialBalance = account.InitialBalance;
        accountToUpdate.IsActive = account.IsActive;

        await db.SaveChangesAsync(cancellationToken);
        return accountToUpdate;
    }

    public async Task<bool> DeactivateAccountAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    )
    {
        var account = await db.FinancialAccounts.FirstOrDefaultAsync(
            existing => existing.Id == id && existing.UserId == userId,
            cancellationToken);

        if (account is null)
            return false;

        account.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
