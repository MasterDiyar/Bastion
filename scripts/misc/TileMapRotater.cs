using Godot;
using System;
using System.Collections.Generic;

public partial class TileMapRotater : Node
{
	[Export] public Vector2[] TilesToRotate = [];
	private HashSet<Vector2I> _tilesToRotate;
	[Export] private TileMapLayer TML;
	private readonly Dictionary<Vector2I, int> _initialAlternativeTiles = [];
	public override void _Ready()
	{
		if (TML == null)
			TML = GetParent<TileMapLayer>();

		foreach (Vector2 tile in TilesToRotate)
			_tilesToRotate.Add(Switch(tile));

		if (TML == null)
			return;

		foreach (Vector2I cell in TML.GetUsedCells()) {
			Vector2I atlasCoords = TML.GetCellAtlasCoords(cell);
			if (_tilesToRotate.Contains(atlasCoords)) 
				_initialAlternativeTiles[cell] = TML.GetCellAlternativeTile(cell);
		}
		
	}

	public static Vector2I Switch(Vector2 d)
	{
		return new Vector2I((int)d.X, (int)d.Y);
	}

	public void Rotate(int step = 1)
	{
		if (TML == null || TML.TileSet == null)
			return;

		foreach (Vector2I cell in TML.GetUsedCells())
		{
			Vector2I atlasCoords = TML.GetCellAtlasCoords(cell);
			if (!_tilesToRotate.Contains(atlasCoords))
				continue;

			int sourceId = TML.GetCellSourceId(cell);
			if (sourceId < 0 || TML.TileSet.GetSource(sourceId) is not TileSetAtlasSource atlasSource)
				continue;

			int altCount = atlasSource.GetAlternativeTilesCount(atlasCoords);
			if (altCount <= 1)
				continue;

			int currentAlt = TML.GetCellAlternativeTile(cell);
			int currentIndex = atlasSource.GetAlternativeTileId(atlasCoords, 0) == currentAlt
				? 0
				: FindAlternativeIndex(atlasSource, atlasCoords, currentAlt);

			int nextIndex = ((currentIndex + step) % altCount + altCount) % altCount;
			int nextAltId = atlasSource.GetAlternativeTileId(atlasCoords, nextIndex);

			TML.SetCell(cell, sourceId, atlasCoords, nextAltId);
		}
	}

	public void Revert()
	{
		if (TML == null)
			return;

		foreach (var (cell, initialAlt) in _initialAlternativeTiles)
		{
			int sourceId = TML.GetCellSourceId(cell);
			Vector2I atlasCoords = TML.GetCellAtlasCoords(cell);

			if (sourceId >= 0 && _tilesToRotate.Contains(atlasCoords))
			{
				TML.SetCell(cell, sourceId, atlasCoords, initialAlt);
			}
		}
	}

	private static int FindAlternativeIndex(TileSetAtlasSource source, Vector2I atlasCoords, int altId)
	{
		int count = source.GetAlternativeTilesCount(atlasCoords);
		for (int i = 0; i < count; i++)
		{
			if (source.GetAlternativeTileId(atlasCoords, i) == altId)
				return i;
		}
		return 0;
	}
}
