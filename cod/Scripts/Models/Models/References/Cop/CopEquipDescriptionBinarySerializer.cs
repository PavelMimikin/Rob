using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Cop
{
	public static class CopEquipDescriptionBinarySerializer
	{
		public static void WriteCopEquipDescription(this IBinaryWriteStream stream0, CopEquipDescription value)
		{
		}

		public static bool TryReadCopEquipDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<PocketSlotDescription> PocketSlotDescriptionEnum, out CopEquipDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<PocketSlotDescription> PocketSlotDescriptionEnum, out Lazy<IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
