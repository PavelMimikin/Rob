using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Barter
{
	public static class BarterRecipeDescriptionBinarySerializer
	{
		public static void WriteBarterRecipeDescription(this IBinaryWriteStream stream0, BarterRecipeDescription value)
		{
		}

		public static bool TryReadBarterRecipeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out BarterRecipeDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out Lazy<IReadOnlyDictionary<InventoryItemDescription, int>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
