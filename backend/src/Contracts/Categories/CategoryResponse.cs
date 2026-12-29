using backend.Enums;

namespace backend.Contracts.Categories;

public sealed record CategoryResponse(
    int Id,
    Guid? UserId,
    bool IsActive,
    string Name,
    CategoryType Type
);
