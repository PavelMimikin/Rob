using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Cop
{
	public static class CopConfigBinarySerializer
	{
		public static void WriteCopConfig(this IBinaryWriteStream stream0, CopConfig value)
		{
		}

		public static bool TryReadCopConfig(this IBinaryReadStream stream0, ReadOnlyEnum<CopPresetDescription> CopPresetDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CopConfig value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CopPresetDescription> CopPresetDescriptionEnum, out Lazy<HashSet<CopPresetDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
