using ArchLens.Contracts.Systems;
using ArchLens.Domain.Systems;

namespace ArchLens.Application.Systems;

public sealed class CreateSystem
{
    private readonly ISystemRepository _repository;

    public CreateSystem(ISystemRepository repository)
    {
        _repository = repository;
    }

    public SystemResponse Execute(CreateSystemRequest request)
    {
        var system = SystemModel.Create(request.Name);
        _repository.Add(system);

        return new SystemResponse(system.Id, system.Name, system.CreatedAt);
    }
}
