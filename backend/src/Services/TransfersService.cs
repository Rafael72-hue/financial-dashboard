using backend.Interfaces;
using backend.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace backend.Services;

public sealed class TransfersService : ITransfersService
{
    public Task<Transfer> CreateTransferAsync(
        Guid userId,
        Transfer transfer,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();

    public Task<IReadOnlyList<Transfer>> GetTransfersByUserAsync(
        Guid userId,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();
}
