using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class InventoryTakeCommandTypeDescription : EnumItem
	{
		private static readonly Enum<InventoryTakeCommandTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly InventoryTakeCommandTypeDescription _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryTakeCommandTypeDescription _003CEquip_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryTakeCommandTypeDescription _003CPocket_003Ek__BackingField;

		public static ReadOnlyEnum<InventoryTakeCommandTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static InventoryTakeCommandTypeDescription Inventory
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory_003Ek__BackingField;
			}
		}

		public static InventoryTakeCommandTypeDescription Equip
		{
			[CompilerGenerated]
			get
			{
				return _003CEquip_003Ek__BackingField;
			}
		}

		public static InventoryTakeCommandTypeDescription Pocket
		{
			[CompilerGenerated]
			get
			{
				return _003CPocket_003Ek__BackingField;
			}
		}

		private InventoryTakeCommandTypeDescription(string id)
			: base(null, 0)
		{
		}
	}
}
