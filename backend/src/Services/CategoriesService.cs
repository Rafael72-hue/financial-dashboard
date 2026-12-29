using backend.Data;
using backend.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public sealed class CategoriesService(AppDbContext db) : ICategoriesService
{
    public async Task<List<Category>> GetAllCategoriesByUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await db.Categories
            .Where(category => category.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Category> CreateCategoryAsync(
        Guid userId,
        Category category,
        CancellationToken cancellationToken
    )
    {
        var newCategory = new Category{
            UserId = userId,
            Color = category.Color,
            IsActive = category.IsActive,
            Name = category.Name,
            Icon = category.Icon,
            Type = category.Type,
        };

        db.Categories.Add(newCategory);

        await db.SaveChangesAsync(cancellationToken);

        return newCategory;
    }

    public async Task<Category?> UpdateCategoryAsync(
        Guid userId,
        int id,
        Category category,
        CancellationToken cancellationToken
    ) {
        var categoryToUpdate = await db.Categories.FirstOrDefaultAsync(
            category => category.Id == id && category.UserId == userId,
            cancellationToken);

        if (categoryToUpdate is null)
            return null;

        categoryToUpdate.Name = category.Name;
        categoryToUpdate.Type = category.Type;
        categoryToUpdate.Color = category.Color;
        categoryToUpdate.Icon = category.Icon;

        await db.SaveChangesAsync(cancellationToken);

        return categoryToUpdate;
    }

    public async Task<bool> DeactivateCategoryAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken
    ) {
        var categoryToDeactivate = await db.Categories.FirstOrDefaultAsync(
            category => category.Id == id && category.UserId == userId,
            cancellationToken);
        
        if (categoryToDeactivate is null) return false;
        categoryToDeactivate.IsActive = false;

        await db.SaveChangesAsync(cancellationToken);

        return true;
    }
}
