using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.HideObject;
using Models.References.LootNode;
using Models.References.LootObject;

namespace Models.References.LootableObjectGroup
{
	public static class LocationLootableObjectGroupDescriptionBinarySerializer
	{
		public static void WriteLocationLootableObjectGroupDescription(this IBinaryWriteStream stream0, LocationLootableObjectGroupDescription value)
		{
		}

		public static bool TryReadLocationLootableObjectGroupDescription(this IBinaryReadStream stream0, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum, ReadOnlyEnum<RandomLootObjectDescription> RandomLootObjectDescriptionEnum, ReadOnlyEnum<StaticLootObjectDescription> StaticLootObjectDescriptionEnum, out LocationLootableObjectGroupDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, out Lazy<IReadOnlyList<LocationHideObjectDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum, out Lazy<IReadOnlyList<LocationLootNodeDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<StaticLootObjectDescription> StaticLootObjectDescriptionEnum, out Lazy<IReadOnlyList<StaticLootObjectDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<RandomLootObjectDescription> RandomLootObjectDescriptionEnum, out Lazy<IReadOnlyList<RandomLootObjectDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
