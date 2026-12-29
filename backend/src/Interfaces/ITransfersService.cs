using backend.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace backend.Interfaces;

public interface ITransfersService
{
    Task<Transfer> CreateTransferAsync(
        Guid userId,
        Transfer transfer,
        CancellationToken cancellationToken
    );

    Task<IReadOnlyList<Transfer>> GetTransfersByUserAsync(
        Guid userId,
        CancellationToken cancellationToken
    );
}
