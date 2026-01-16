namespace ArchLens.Domain.Systems;

public sealed class SystemModel
{
    public Guid Id { get; }
    public string Name { get; }
    public DateTimeOffset CreatedAt { get; }

    public SystemModel(Guid id, string name, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("System name cannot be empty.", nameof(name));

        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    public static SystemModel Create(string name)
        => new(Guid.NewGuid(), name, DateTimeOffset.UtcNow);
}
