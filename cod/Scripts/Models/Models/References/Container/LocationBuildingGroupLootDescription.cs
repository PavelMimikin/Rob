using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.LootNode;
using References.Attributes;

namespace Models.References.Container
{
	[BinarySerializable]
	public class LocationBuildingGroupLootDescription
	{
		[CompilerGenerated]
		private readonly int _003CIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<LocationContainerDescription>> _003CContainersLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<LocationLootNodeDescription>> _003CLootNodesLazy_003Ek__BackingField;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return _003CIndex_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<LocationContainerDescription>> ContainersLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CContainersLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationContainerDescription> Containers
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<LocationLootNodeDescription>> LootNodesLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodesLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationLootNodeDescription> LootNodes
		{
			get
			{
				return null;
			}
		}

		public LocationBuildingGroupLootDescription(int index, Lazy<IReadOnlyList<LocationContainerDescription>> containersLazy, Lazy<IReadOnlyList<LocationLootNodeDescription>> lootNodesLazy)
		{
		}

		public static LocationBuildingGroupLootDescription New(int index, IReadOnlyList<LocationContainerDescription> containers, IReadOnlyList<LocationLootNodeDescription> lootNodes)
		{
			return null;
		}
	}
}
