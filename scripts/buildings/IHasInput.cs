using Generations.scripts.world;

namespace Generations.scripts.buildings;

public interface IHasInput
{
    bool CanPut {get;set;}
    void Put(ResourceType type, float amount);
}