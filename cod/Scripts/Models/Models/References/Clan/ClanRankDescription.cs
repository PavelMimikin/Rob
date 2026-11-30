using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class ClanRankDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CCanInviteAndManageRequests_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanKickOut_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanChangeRanks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanMakeLeader_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanPublishAnnouncement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanChangeSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanParticipateInClanBattle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanKickFromClanBattle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanPlaceClanBattleBet_003Ek__BackingField;

		public bool CanInviteAndManageRequests
		{
			[CompilerGenerated]
			get
			{
				return _003CCanInviteAndManageRequests_003Ek__BackingField;
			}
		}

		public bool CanKickOut
		{
			[CompilerGenerated]
			get
			{
				return _003CCanKickOut_003Ek__BackingField;
			}
		}

		public bool CanChangeRanks
		{
			[CompilerGenerated]
			get
			{
				return _003CCanChangeRanks_003Ek__BackingField;
			}
		}

		public bool CanMakeLeader
		{
			[CompilerGenerated]
			get
			{
				return _003CCanMakeLeader_003Ek__BackingField;
			}
		}

		public bool CanPublishAnnouncement
		{
			[CompilerGenerated]
			get
			{
				return _003CCanPublishAnnouncement_003Ek__BackingField;
			}
		}

		public bool CanChangeSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CCanChangeSettings_003Ek__BackingField;
			}
		}

		public bool CanParticipateInClanBattle
		{
			[CompilerGenerated]
			get
			{
				return _003CCanParticipateInClanBattle_003Ek__BackingField;
			}
		}

		public bool CanKickFromClanBattle
		{
			[CompilerGenerated]
			get
			{
				return _003CCanKickFromClanBattle_003Ek__BackingField;
			}
		}

		public bool CanPlaceClanBattleBet
		{
			[CompilerGenerated]
			get
			{
				return _003CCanPlaceClanBattleBet_003Ek__BackingField;
			}
		}

		public bool CanChangeAppointmentStartTime
		{
			get
			{
				return false;
			}
		}

		public bool CanCancelBets
		{
			get
			{
				return false;
			}
		}

		public ClanRankDescription(string id, int index, bool canInviteAndManageRequests, bool canKickOut, bool canChangeRanks, bool canMakeLeader, bool canPublishAnnouncement, bool canChangeSettings, bool canParticipateInClanBattle, bool canKickFromClanBattle, bool canPlaceClanBattleBet)
			: base(null, 0)
		{
		}
	}
}
