using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Builder
{
	public class OutbuildingSlotDescription : EnumItem
	{
		private static readonly Enum<OutbuildingSlotDescription> _enum;

		[CompilerGenerated]
		private static readonly OutbuildingSlotDescription _003CSlot0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly OutbuildingSlotDescription _003CSlot1_003Ek__BackingField;

		public static ReadOnlyEnum<OutbuildingSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static OutbuildingSlotDescription Slot0
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot0_003Ek__BackingField;
			}
		}

		public static OutbuildingSlotDescription Slot1
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot1_003Ek__BackingField;
			}
		}

		private OutbuildingSlotDescription(string id)
			: base(null, 0)
		{
		}
	}
}
