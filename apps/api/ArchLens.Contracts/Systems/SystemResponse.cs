namespace ArchLens.Contracts.Systems;

public sealed record SystemResponse(
    Guid Id,
    string Name,
    DateTimeOffset CreatedAt
);
