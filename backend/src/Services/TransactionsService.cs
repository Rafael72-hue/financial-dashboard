using backend.Enums;
using backend.Interfaces;
using backend.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace backend.Services;

public sealed class TransactionsService : ITransactionsService
{
    public Task<IReadOnlyList<Transaction>> GetTransactionsByUserAsync(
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
    ) => throw new NotImplementedException();

    public Task<Transaction> CreateTransactionAsync(
        Guid userId,
        Transaction transaction,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<Transaction?> GetTransactionByIdAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<Transaction?> UpdateTransactionAsync(
        Guid userId,
        int id,
        Transaction transaction,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<bool> CancelOrDeleteTransactionAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();
}
