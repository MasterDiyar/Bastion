using Godot;
using System;
using Godot.Collections;
namespace Generations.scripts.world;


public partial class ResourceLayer : TileMapLayer
{
	
	[Export] public Dictionary<Vector2I, ResourceType> Resources = new();
	public Dictionary<Vector2I, ResourceType> GridOfResources = new();
	public override void _Ready()
	{
		GridOfResources.Clear();

		if (Resources == null || Resources.Count == 0)
			return;

		foreach (Vector2I cell in GetUsedCells())
		{
			Vector2I atlasCoords = GetCellAtlasCoords(cell);

			if (Resources.TryGetValue(atlasCoords, out ResourceType resourceType))
				GridOfResources[cell] = resourceType;
		}
	}

	public bool TryGetResource(Vector2I cell, out ResourceType resource)
	{
		return GridOfResources.TryGetValue(cell, out resource);
	}

	public ResourceType GetResource(Vector2I cell)
	{
		return GridOfResources.TryGetValue(cell, out ResourceType resource) ? resource : ResourceType.Null;
	}
	
}
