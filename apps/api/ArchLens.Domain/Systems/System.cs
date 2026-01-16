namespace ArchLens.Domain.Systems;

public sealed class SystemRecord
{
    public Guid Id { get; }
    public string Name { get; }

    public SystemRecord(Guid id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("System name is required.", nameof(name));

        Id = id;
        Name = name.Trim();
    }
}
