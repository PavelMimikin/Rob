using System.Collections.Generic;
using Models.Models.ClanBattleMember;
using Models.References;

namespace Game.Battle
{
	public class ClanBattleTeamMembersModel
	{
		public readonly HashSet<ClanBattleMemberModel> ActiveMembers;

		public readonly HashSet<ClanBattleMemberModel> LeftOrDeadMembers;

		public readonly Dictionary<BattleCharacterSlotDescription, ClanBattleMemberModel> ModelByCharacterSlot;

		public void Clear()
		{
		}
	}
}
