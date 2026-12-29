using backend.Data;
using backend.Enums;
using backend.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace backend.Services;

public sealed class TransactionsService(AppDbContext db) : ITransactionsService
{
    public async Task<IReadOnlyList<Transaction>> GetTransactionsByUserAsync(
        Guid userId,
        DateOnly? from,
        DateOnly? to,
        int? accountId,
        int? categoryId,
        TransactionType? type,
        TransactionStatus? status,
        int? page,
        int? pageSize,
        CancellationToken cancellationToken
    )
    {
        var query = db.Transactions.Where(transaction => transaction.UserId == userId);

        if (from.HasValue)
        {
            var start = new DateTimeOffset(from.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));
            query = query.Where(transaction => transaction.OccurredAt >= start);
        }
        if (to.HasValue)
        {
            var end = new DateTimeOffset(to.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));
            query = query.Where(transaction => transaction.OccurredAt < end);
        }
        if (accountId.HasValue)
            query = query.Where(transaction => transaction.AccountId == accountId.Value);
        if (categoryId.HasValue)
            query = query.Where(transaction => transaction.CategoryId == categoryId.Value);
        if (type.HasValue)
            query = query.Where(transaction => transaction.Type == type.Value);
        if (status.HasValue)
            query = query.Where(transaction => transaction.Status == status.Value);

        var pageNumber = Math.Max(page ?? 1, 1);
        var pageLength = Math.Clamp(pageSize ?? 50, 1, 100);
        return await query
            .OrderByDescending(transaction => transaction.OccurredAt)
            .ThenByDescending(transaction => transaction.Id)
            .Skip((pageNumber - 1) * pageLength)
            .Take(pageLength)
            .ToListAsync(cancellationToken);
    }

    public async Task<Transaction> CreateTransactionAsync(
        Guid userId,
        Transaction transaction,
        CancellationToken cancellationToken
    )
    {
        await ValidateReferencesAsync(userId, transaction, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        var newTransaction = new Transaction
        {
            UserId = userId,
            AccountId = transaction.AccountId,
            CategoryId = transaction.CategoryId,
            Type = transaction.Type,
            Description = transaction.Description.Trim(),
            Amount = transaction.Amount,
            Status = transaction.Status,
            Notes = transaction.Notes,
            DueDate = transaction.DueDate,
            OccurredAt = transaction.OccurredAt == default ? now : transaction.OccurredAt,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Transactions.Add(newTransaction);
        await db.SaveChangesAsync(cancellationToken);
        return newTransaction;
    }

    public async Task<Transaction?> GetTransactionByIdAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    ) => await db.Transactions.FirstOrDefaultAsync(
        transaction => transaction.Id == id && transaction.UserId == userId,
        cancellationToken);

    public async Task<Transaction?> UpdateTransactionAsync(
        Guid userId,
        int id,
        Transaction transaction,
        CancellationToken cancellationToken
    )
    {
        var transactionToUpdate = await db.Transactions.FirstOrDefaultAsync(
            existing => existing.Id == id && existing.UserId == userId,
            cancellationToken);
        if (transactionToUpdate is null)
            return null;

        await ValidateReferencesAsync(userId, transaction, cancellationToken);
        transactionToUpdate.AccountId = transaction.AccountId;
        transactionToUpdate.CategoryId = transaction.CategoryId;
        transactionToUpdate.Type = transaction.Type;
        transactionToUpdate.Description = transaction.Description.Trim();
        transactionToUpdate.Amount = transaction.Amount;
        transactionToUpdate.Status = transaction.Status;
        transactionToUpdate.Notes = transaction.Notes;
        transactionToUpdate.DueDate = transaction.DueDate;
        transactionToUpdate.OccurredAt = transaction.OccurredAt;
        transactionToUpdate.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return transactionToUpdate;
    }

    public async Task<bool> DeleteTransactionAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    )
    {
        var transaction = await db.Transactions.FirstOrDefaultAsync(
            existing => existing.Id == id && existing.UserId == userId,
            cancellationToken);
        if (transaction is null)
            return false;

        db.Transactions.Remove(transaction);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task ValidateReferencesAsync(
        Guid userId,
        Transaction transaction,
        CancellationToken cancellationToken)
    {
        var accountExists = await db.FinancialAccounts.AnyAsync(
            account => account.Id == transaction.AccountId && account.UserId == userId,
            cancellationToken);
        if (!accountExists)
            throw new ArgumentException("A conta informada não existe ou não pertence ao usuário.");

        var categoryExists = await db.Categories
            .Where(category => category.Id == transaction.CategoryId &&
                (category.UserId == userId || category.UserId == null))
            .AnyAsync(cancellationToken);
        if (!categoryExists)
            throw new ArgumentException("A categoria informada não existe ou não pertence ao usuário.");
    }
}
