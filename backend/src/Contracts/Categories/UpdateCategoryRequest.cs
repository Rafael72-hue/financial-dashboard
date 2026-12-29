using backend.Enums;

namespace backend.Contracts.Categories;

public sealed record UpdateCategoryRequest(
    string Name,
    CategoryType Type,
    string Color = "",
    string Icon = ""
);
