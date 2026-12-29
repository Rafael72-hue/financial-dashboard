using backend.Enums;

namespace backend.Contracts.Categories;

public sealed record CreateCategoryRequest(
    string Name,
    CategoryType Type,
    string Color = "",
    string Icon = "",
    bool IsActive = true
);
