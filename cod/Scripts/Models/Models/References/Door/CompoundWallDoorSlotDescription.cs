using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Door
{
	public class CompoundWallDoorSlotDescription : EnumItem
	{
		private static readonly Enum<CompoundWallDoorSlotDescription> _enum;

		[CompilerGenerated]
		private static readonly CompoundWallDoorSlotDescription _003CSlot0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CompoundWallDoorSlotDescription _003CSlot1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CompoundWallDoorSlotDescription _003CSlot2_003Ek__BackingField;

		public static ReadOnlyEnum<CompoundWallDoorSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CompoundWallDoorSlotDescription Slot0
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot0_003Ek__BackingField;
			}
		}

		public static CompoundWallDoorSlotDescription Slot1
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot1_003Ek__BackingField;
			}
		}

		public static CompoundWallDoorSlotDescription Slot2
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot2_003Ek__BackingField;
			}
		}

		private CompoundWallDoorSlotDescription(string id)
			: base(null, 0)
		{
		}
	}
}
