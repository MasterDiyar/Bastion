using Generations.scripts.world;

namespace Generations.scripts.buildings;

public interface IHasOutput
{
    bool CanTake(ResourceType type, float amount);
    void Take(ResourceType type, float amount);
}