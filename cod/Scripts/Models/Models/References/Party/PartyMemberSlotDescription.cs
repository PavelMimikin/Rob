using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Party
{
	public class PartyMemberSlotDescription : EnumItem
	{
		private static readonly Enum<PartyMemberSlotDescription> _enum;

		[CompilerGenerated]
		private static readonly PartyMemberSlotDescription _003CSlot0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PartyMemberSlotDescription _003CSlot1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PartyMemberSlotDescription _003CSlot2_003Ek__BackingField;

		public static ReadOnlyEnum<PartyMemberSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PartyMemberSlotDescription Slot0
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot0_003Ek__BackingField;
			}
		}

		public static PartyMemberSlotDescription Slot1
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot1_003Ek__BackingField;
			}
		}

		public static PartyMemberSlotDescription Slot2
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot2_003Ek__BackingField;
			}
		}

		private PartyMemberSlotDescription(string id)
			: base(null, 0)
		{
		}
	}
}
