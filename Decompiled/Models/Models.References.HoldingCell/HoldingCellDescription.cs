using System.Numerics;
using Models.References.Location;
using References.Attributes;

namespace Models.References.HoldingCell;

[BinarySerializable]
public class HoldingCellDescription
{
	public Vector3 Position { get; }

	public OrientedPoint[] SpawnPointsInside { get; }

	public OrientedPoint[] SpawnPointsOutside { get; }

	public HoldingCellDescription(Vector3 position, OrientedPoint[] spawnPointsInside, OrientedPoint[] spawnPointsOutside)
	{
	}
}
