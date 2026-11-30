using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.Inventory;

namespace Models.References.Collection
{
	public static class CollectionDescriptionBinarySerializer
	{
		public static void WriteCollectionDescription(this IBinaryWriteStream stream0, CollectionDescription value)
		{
		}

		public static bool TryReadCollectionDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CollectionDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out Lazy<IReadOnlyList<CollectionRequiredItem>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
