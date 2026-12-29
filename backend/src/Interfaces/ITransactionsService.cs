using backend.Enums;
using backend.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace backend.Interfaces;

public interface ITransactionsService
{
    Task<IReadOnlyList<Transaction>> GetTransactionsByUserAsync(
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
    );

    Task<Transaction> CreateTransactionAsync(
        Guid userId,
        Transaction transaction,
        CancellationToken cancellationToken
    );

    Task<Transaction?> GetTransactionByIdAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    );

    Task<Transaction?> UpdateTransactionAsync(
        Guid userId,
        int id,
        Transaction transaction,
        CancellationToken cancellationToken
    );

    Task<bool> CancelOrDeleteTransactionAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    );
}
