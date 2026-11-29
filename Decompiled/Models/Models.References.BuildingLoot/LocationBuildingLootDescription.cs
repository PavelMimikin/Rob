using System.Numerics;

namespace Models.References.BuildingLoot;

public class LocationBuildingLootDescription
{
	public BuildingLootEntityIds EntityIds { get; }

	public Vector3 Position { get; }

	public LocationBuildingLootDescription(BuildingLootEntityIds entityIds, Vector3 position)
	{
	}
}
