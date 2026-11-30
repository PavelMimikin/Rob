using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Collection
{
	public static class CollectionTableSlotDescriptionBinarySerializer
	{
		public static void WriteCollectionTableSlotDescription(this IBinaryWriteStream stream0, CollectionTableSlotDescription value)
		{
		}

		public static bool TryReadCollectionTableSlotDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CollectionDescription> CollectionDescriptionEnum, ReadOnlyEnum<CollectionTableUpgradeSlotDescription> CollectionTableUpgradeSlotDescriptionEnum, out CollectionTableSlotDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CollectionDescription> CollectionDescriptionEnum, out Lazy<IReadOnlyList<CollectionDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
