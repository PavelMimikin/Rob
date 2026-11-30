using System.Runtime.CompilerServices;
using Models.Data;
using Models.Data.Clan;
using Models.References;
using Models.References.Clan;
using Models.References.ClanBattle;

namespace Models.Models.ClanBattleMember
{
	public class ClanBattleMemberModel
	{
		private readonly ClanBattleMemberData _data;

		private readonly ClanBattleCharacterPositionData _positionData;

		[CompilerGenerated]
		private readonly ClanBattleMemberSlotDescription _003CClanBattleMemberSlotDescription_003Ek__BackingField;

		public ClanBattleMemberSlotDescription ClanBattleMemberSlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleMemberSlotDescription_003Ek__BackingField;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public bool IsAlive
		{
			get
			{
				return false;
			}
		}

		public BattleCharacterSlotDescription BattleCharacterSlotDescription
		{
			get
			{
				return null;
			}
		}

		public ClanBattleLeftReason LeftReason
		{
			get
			{
				return null;
			}
		}

		public ClanRankDescription Rank
		{
			get
			{
				return null;
			}
		}

		public string Nickname
		{
			get
			{
				return null;
			}
		}

		public int X
		{
			get
			{
				return 0;
			}
		}

		public int Z
		{
			get
			{
				return 0;
			}
		}

		public ClanBattleMemberModel(ClanBattleMemberData data, ClanBattleMemberSlotDescription clanBattleMemberSlotDescription, ClanBattleCharacterPositionData positionData)
		{
		}

		public void Set(BattleCharacterSlotDescription slotDescription, ClanRankDescription rank, string nickname)
		{
		}

		public void UpdateClanRank(ClanRankDescription clanRank)
		{
		}

		public void Unset()
		{
		}

		public void SetPosition(int x, int z)
		{
		}

		public void SetLeft(ClanBattleLeftReason leftReason)
		{
		}
	}
}
