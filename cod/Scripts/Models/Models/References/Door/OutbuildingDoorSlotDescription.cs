using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Door
{
	public class OutbuildingDoorSlotDescription : EnumItem
	{
		private static readonly Enum<OutbuildingDoorSlotDescription> _enum;

		[CompilerGenerated]
		private static readonly OutbuildingDoorSlotDescription _003CSlot0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly OutbuildingDoorSlotDescription _003CSlot1_003Ek__BackingField;

		public static ReadOnlyEnum<OutbuildingDoorSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static OutbuildingDoorSlotDescription Slot0
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot0_003Ek__BackingField;
			}
		}

		public static OutbuildingDoorSlotDescription Slot1
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot1_003Ek__BackingField;
			}
		}

		private OutbuildingDoorSlotDescription(string id)
			: base(null, 0)
		{
		}
	}
}
