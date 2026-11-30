using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Clan;

namespace Models.ReferencesProject.Descriptions.Clan
{
	public static class ClanRankDescriptions
	{
		private static readonly Enum<ClanRankDescription> _enum;

		[CompilerGenerated]
		private static readonly ClanRankDescription _003CRank0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanRankDescription _003CRank1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanRankDescription _003CRank2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanRankDescription _003CRank3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanRankDescription[] _003COrderedRanks_003Ek__BackingField;

		public static ReadOnlyEnum<ClanRankDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ClanRankDescription Rank0
		{
			[CompilerGenerated]
			get
			{
				return _003CRank0_003Ek__BackingField;
			}
		}

		public static ClanRankDescription Rank1
		{
			[CompilerGenerated]
			get
			{
				return _003CRank1_003Ek__BackingField;
			}
		}

		public static ClanRankDescription Rank2
		{
			[CompilerGenerated]
			get
			{
				return _003CRank2_003Ek__BackingField;
			}
		}

		public static ClanRankDescription Rank3
		{
			[CompilerGenerated]
			get
			{
				return _003CRank3_003Ek__BackingField;
			}
		}

		public static ClanRankDescription ClanCreatorRank
		{
			get
			{
				return null;
			}
		}

		public static ClanRankDescription ClanJoinRank
		{
			get
			{
				return null;
			}
		}

		public static ClanRankDescription AfterChangeLeaderRank
		{
			get
			{
				return null;
			}
		}

		public static ClanRankDescription[] OrderedRanks
		{
			[CompilerGenerated]
			get
			{
				return _003COrderedRanks_003Ek__BackingField;
			}
		}

		private static ClanRankDescription New(string id, bool canInviteAndManageRequests, bool canKickOut, bool canChangeRanks, bool canMakeLeader, bool canPublishAnnouncement, bool canChangeSettings, bool canParticipateInClanBattle, bool canKickFromClanBattle, bool canPlaceClanBattleBet)
		{
			return null;
		}
	}
}
