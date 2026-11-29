using System.Numerics;
using Models.Utils.EnumItem;

namespace Models.References.LocationReplicationGroup;

public class LocationReplicationGroupDescription : MyEnumItem
{
	public int EntityId { get; }

	public Vector3 Position { get; }

	public int[] LootNodeEntityIds { get; }

	public int[] StaticLootObjectEntityIds { get; }

	public int[] RandomLootObjectEntityIds { get; }

	public int[] PointOfInterestEntityIds { get; }

	public LocationReplicationGroupDescription(int index, int entityId, Vector3 position, int[] lootNodeEntityIds, int[] staticLootObjectEntityIds, int[] randomLootObjectEntityIds, int[] pointOfInterestEntityIds)
		: base(null, 0)
	{
	}
}
