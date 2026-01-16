using ArchLens.Contracts.Health;

namespace ArchLens.Application.Health;

public static class GetHealth
{
    public static HealthResponse Execute() => new("ok");
}
