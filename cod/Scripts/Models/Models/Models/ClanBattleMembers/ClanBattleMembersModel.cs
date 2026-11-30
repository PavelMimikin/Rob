using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.Data.Clan;
using Models.Models.ClanBattleMember;
using Models.References;
using Models.References.Clan;
using Models.References.ClanBattle;

namespace Models.Models.ClanBattleMembers
{
	public class ClanBattleMembersModel : IEnumerable<ClanBattleMemberModel>, IEnumerable
	{
		private readonly List<ClanBattleMemberSlotDescription> _free;

		private readonly Dictionary<ClanBattleMemberSlotDescription, ClanBattleMemberModel> _modelByMemberSlot;

		private readonly Dictionary<BattleCharacterSlotDescription, ClanBattleMemberModel> _modelByCharacterSlot;

		public IReadOnlyDictionary<ClanBattleMemberSlotDescription, ClanBattleMemberModel> MemberModelByMemberSlot
		{
			get
			{
				return null;
			}
		}

		public ClanBattleMembersModel(ReferenceMapData<ClanBattleMemberSlotDescription, ClanBattleMemberData> clanMembersData, ClanBattleTeamPositionsData clanBattleTeamPositionsData)
		{
		}

		public void Add(BattleCharacterSlotDescription slotDescription, ClanRankDescription rank, string nickname)
		{
		}

		public void Remove(BattleCharacterSlotDescription slotDescription)
		{
		}

		public void CharacterLeftBattle(BattleCharacterSlotDescription slotDescription, ClanBattleLeftReason leftReason)
		{
		}

		public bool TryGetModel(BattleCharacterSlotDescription slot, out ClanBattleMemberModel clanBattleMemberModel)
		{
			clanBattleMemberModel = null;
			return false;
		}

		public IEnumerator<ClanBattleMemberModel> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
