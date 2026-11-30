using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Party
{
	public class PartyInviteSlotDescription : EnumItem
	{
		private static readonly Enum<PartyInviteSlotDescription> _enum;

		[CompilerGenerated]
		private static readonly PartyInviteSlotDescription _003CSlot0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PartyInviteSlotDescription _003CSlot1_003Ek__BackingField;

		public static ReadOnlyEnum<PartyInviteSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PartyInviteSlotDescription Slot0
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot0_003Ek__BackingField;
			}
		}

		public static PartyInviteSlotDescription Slot1
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot1_003Ek__BackingField;
			}
		}

		private PartyInviteSlotDescription(string id)
			: base(null, 0)
		{
		}
	}
}
