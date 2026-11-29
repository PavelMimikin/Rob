using System;
using System.Collections.Generic;
using Models.MathUtils;
using Models.References.HideObject;
using Models.References.LootNode;
using Models.References.LootObject;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.LootableObjectGroup;

[BinarySerializable]
public class LocationLootableObjectGroupDescription : MyEnumItem
{
	public int EntityId { get; }

	public AABB ResetZoneAabb { get; }

	public Lazy<IReadOnlyList<LocationHideObjectDescription>> HideObjectsLazy { get; }

	public IReadOnlyList<LocationHideObjectDescription> HideObjects => null;

	public Lazy<IReadOnlyList<LocationLootNodeDescription>> LootNodesLazy { get; }

	public IReadOnlyList<LocationLootNodeDescription> LootNodes => null;

	public Lazy<IReadOnlyList<StaticLootObjectDescription>> StaticLootObjectsLazy { get; }

	public IReadOnlyList<StaticLootObjectDescription> StaticLootObjects => null;

	public Lazy<IReadOnlyList<RandomLootObjectDescription>> RandomLootObjectsLazy { get; }

	public IReadOnlyList<RandomLootObjectDescription> RandomLootObjects => null;

	public LocationLootableObjectGroupDescription(string id, int index, int entityId, AABB resetZoneAabb, Lazy<IReadOnlyList<LocationHideObjectDescription>> hideObjectsLazy, Lazy<IReadOnlyList<LocationLootNodeDescription>> lootNodesLazy, Lazy<IReadOnlyList<StaticLootObjectDescription>> staticLootObjectsLazy, Lazy<IReadOnlyList<RandomLootObjectDescription>> randomLootObjectsLazy)
		: base(null, 0)
	{
	}

	public static LocationLootableObjectGroupDescription New(string id, int index, int entityId, AABB resetZoneAabb, IReadOnlyList<LocationHideObjectDescription> hideObjects, IReadOnlyList<LocationLootNodeDescription> lootNodes, IReadOnlyList<StaticLootObjectDescription> staticLootObjects, IReadOnlyList<RandomLootObjectDescription> randomLootObjects)
	{
		return null;
	}
}
