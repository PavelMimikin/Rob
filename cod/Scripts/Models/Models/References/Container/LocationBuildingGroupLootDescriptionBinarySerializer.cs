using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.LootNode;

namespace Models.References.Container
{
	public static class LocationBuildingGroupLootDescriptionBinarySerializer
	{
		public static void WriteLocationBuildingGroupLootDescription(this IBinaryWriteStream stream0, LocationBuildingGroupLootDescription value)
		{
		}

		public static bool TryReadLocationBuildingGroupLootDescription(this IBinaryReadStream stream0, ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum, ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum, out LocationBuildingGroupLootDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum, out Lazy<IReadOnlyList<LocationContainerDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum, out Lazy<IReadOnlyList<LocationLootNodeDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
