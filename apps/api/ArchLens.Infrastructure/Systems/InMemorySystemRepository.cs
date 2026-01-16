using ArchLens.Application.Systems;
using ArchLens.Domain.Systems;

namespace ArchLens.Infrastructure.Systems;

public sealed class InMemorySystemRepository : ISystemRepository
{
    // Static store so it persists while the process is running
    private static readonly List<SystemModel> _systems = new();

    public void Add(SystemModel system)
    {
        _systems.Add(system);
    }

    public IReadOnlyCollection<SystemModel> GetAll()
    {
        return _systems
            .OrderByDescending(x => x.CreatedAt)
            .ToList();
    }
}
