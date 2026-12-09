namespace BoardGameStore.Application.Catalog.Models;

public sealed record CreateCategoryRequest(string Name, string? Description);

public sealed record UpdateCategoryRequest(string Name, string? Description);

public sealed record CategoryResponse(Guid Id, string Name, string? Description);
