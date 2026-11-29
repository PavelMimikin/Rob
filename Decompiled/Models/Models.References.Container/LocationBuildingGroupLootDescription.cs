using System;
using System.Collections.Generic;
using Models.References.LootNode;
using References.Attributes;

namespace Models.References.Container;

[BinarySerializable]
public class LocationBuildingGroupLootDescription
{
	public int Index { get; }

	public Lazy<IReadOnlyList<LocationContainerDescription>> ContainersLazy { get; }

	public IReadOnlyList<LocationContainerDescription> Containers => null;

	public Lazy<IReadOnlyList<LocationLootNodeDescription>> LootNodesLazy { get; }

	public IReadOnlyList<LocationLootNodeDescription> LootNodes => null;

	public LocationBuildingGroupLootDescription(int index, Lazy<IReadOnlyList<LocationContainerDescription>> containersLazy, Lazy<IReadOnlyList<LocationLootNodeDescription>> lootNodesLazy)
	{
	}

	public static LocationBuildingGroupLootDescription New(int index, IReadOnlyList<LocationContainerDescription> containers, IReadOnlyList<LocationLootNodeDescription> lootNodes)
	{
		return null;
	}
}
