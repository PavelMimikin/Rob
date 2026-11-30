using Models.References;
using Models.References.ClanBattle;

namespace Game.Battle
{
	public class ClanBattleTeamsCacheModel
	{
		public readonly ClanBattleTeamMembersModel Attackers;

		public readonly ClanBattleTeamMembersModel Defenders;

		public ClanBattleTeamDescription PlayerTeam { get; set; }

		public ClanBattleMemberSlotDescription PlayerTeamSlot { get; set; }

		public bool IsAlly(BattleCharacterSlotDescription slotDescription)
		{
			return false;
		}

		public void Clear()
		{
		}

		public bool TryGetClanBattleTeam(out ClanBattleTeamMembersModel teamMembersModel)
		{
			teamMembersModel = null;
			return false;
		}
	}
}
