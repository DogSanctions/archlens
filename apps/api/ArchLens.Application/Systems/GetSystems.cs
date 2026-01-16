using ArchLens.Contracts.Systems;
using System.Linq;

namespace ArchLens.Application.Systems;

public sealed class GetSystems
{
    private readonly ISystemRepository _repository;

    public GetSystems(ISystemRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyCollection<SystemResponse> Execute()
        => _repository
            .GetAll()
            .Select(s => new SystemResponse(s.Id, s.Name, s.CreatedAt))
            .ToList();
}
