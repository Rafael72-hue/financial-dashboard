using backend.Data;
using backend.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace backend.Services;

public sealed class TransfersService(AppDbContext db) : ITransfersService
{
    public async Task<Transfer> CreateTransferAsync(
        Guid userId,
        Transfer transfer,
        CancellationToken cancellationToken
    )
    {
        var sourceExists = await db.FinancialAccounts.AnyAsync(
            account => account.Id == transfer.SourceAccountId && account.UserId == userId,
            cancellationToken);
        var destinationExists = await db.FinancialAccounts.AnyAsync(
            account => account.Id == transfer.DestinationAccountId && account.UserId == userId,
            cancellationToken);
        if (!sourceExists || !destinationExists)
            throw new ArgumentException("As contas informadas não existem ou não pertencem ao usuário.");

        var newTransfer = new Transfer
        {
            UserId = userId,
            SourceAccountId = transfer.SourceAccountId,
            DestinationAccountId = transfer.DestinationAccountId,
            Description = transfer.Description.Trim(),
            Amount = transfer.Amount,
            OccurredAt = transfer.OccurredAt == default ? DateTimeOffset.UtcNow : transfer.OccurredAt
        };

        db.Transfers.Add(newTransfer);
        await db.SaveChangesAsync(cancellationToken);
        return newTransfer;
    }

    public async Task<IReadOnlyList<Transfer>> GetTransfersByUserAsync(
        Guid userId,
        CancellationToken cancellationToken
    ) => await db.Transfers
        .Where(transfer => transfer.UserId == userId)
        .OrderByDescending(transfer => transfer.OccurredAt)
        .ToListAsync(cancellationToken);
}
