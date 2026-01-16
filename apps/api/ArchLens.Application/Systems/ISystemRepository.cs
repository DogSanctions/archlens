using ArchLens.Domain.Systems;

namespace ArchLens.Application.Systems;

public interface ISystemRepository
{
    void Add(SystemModel system);
    IReadOnlyCollection<SystemModel> GetAll();
}
