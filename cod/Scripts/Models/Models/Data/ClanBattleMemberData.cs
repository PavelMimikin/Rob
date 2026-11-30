using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Clan;
using Models.References.ClanBattle;

namespace Models.Data
{
	public class ClanBattleMemberData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<ClanBattleLeftReason> _003CLeftReason_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanRankDescription> _003CRank_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BattleCharacterSlotDescription> _003CBattleCharacterSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CNickname_003Ek__BackingField;

		public IPrimitiveData<ClanBattleLeftReason> LeftReason
		{
			[CompilerGenerated]
			get
			{
				return _003CLeftReason_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanRankDescription> Rank
		{
			[CompilerGenerated]
			get
			{
				return _003CRank_003Ek__BackingField;
			}
		}

		public IPrimitiveData<BattleCharacterSlotDescription> BattleCharacterSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleCharacterSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Nickname
		{
			[CompilerGenerated]
			get
			{
				return _003CNickname_003Ek__BackingField;
			}
		}
	}
}
