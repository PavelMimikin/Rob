using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory
{
	public class SlotSourceDescription : EnumItem
	{
		private static readonly Enum<SlotSourceDescription> _enum;

		[CompilerGenerated]
		private static readonly SlotSourceDescription _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SlotSourceDescription _003CEquip_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SlotSourceDescription _003CPocket_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SlotSourceDescription _003CExternalInventory_003Ek__BackingField;

		public static ReadOnlyEnum<SlotSourceDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static SlotSourceDescription Inventory
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory_003Ek__BackingField;
			}
		}

		public static SlotSourceDescription Equip
		{
			[CompilerGenerated]
			get
			{
				return _003CEquip_003Ek__BackingField;
			}
		}

		public static SlotSourceDescription Pocket
		{
			[CompilerGenerated]
			get
			{
				return _003CPocket_003Ek__BackingField;
			}
		}

		public static SlotSourceDescription ExternalInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CExternalInventory_003Ek__BackingField;
			}
		}

		private SlotSourceDescription(string id)
			: base(null, 0)
		{
		}
	}
}
