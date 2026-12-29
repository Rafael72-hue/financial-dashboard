using backend.Models;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace backend.Interfaces;

public interface ICategoriesService
{
    Task<List<Category>> GetAllCategoriesByUserAsync(
        Guid userId,
        CancellationToken cancellationToken
    );

    Task<Category> CreateCategoryAsync(
        Guid userId,
        Category category,
        CancellationToken cancellationToken
    );

    Task<Category?> UpdateCategoryAsync(
        Guid userId,
        int id,
        Category category,
        CancellationToken cancellationToken
    );

    Task<bool> DeactivateCategoryAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    );
}
