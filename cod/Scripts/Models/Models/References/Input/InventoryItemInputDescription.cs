using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Input
{
	public class InventoryItemInputDescription : EnumItem
	{
		private static readonly Enum<InventoryItemInputDescription> _enum;

		[CompilerGenerated]
		private static readonly InventoryItemInputDescription _003CStartUse_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly InventoryItemInputDescription _003CStopUse_003Ek__BackingField;

		public static ReadOnlyEnum<InventoryItemInputDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static InventoryItemInputDescription StartUse
		{
			[CompilerGenerated]
			get
			{
				return _003CStartUse_003Ek__BackingField;
			}
		}

		public static InventoryItemInputDescription StopUse
		{
			[CompilerGenerated]
			get
			{
				return _003CStopUse_003Ek__BackingField;
			}
		}

		private InventoryItemInputDescription(string id)
			: base(null, 0)
		{
		}
	}
}
