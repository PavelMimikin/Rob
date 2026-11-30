using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Battle;
using Models.References.Inventory;
using Models.References.Realm;

namespace Models.References.Trader
{
	public static class TraderInventoryDescriptionBinarySerializer
	{
		public static void WriteTraderInventoryDescription(this IBinaryWriteStream stream0, TraderInventoryDescription value)
		{
		}

		public static bool TryReadTraderInventoryDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out TraderInventoryDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out Lazy<IReadOnlyList<InventoryItemDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out Lazy<IReadOnlyDictionary<TierDescription, IReadOnlyList<InventoryItemDescription>>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out Lazy<HashSet<PlayerRoleDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
