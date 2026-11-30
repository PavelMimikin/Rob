using Models.References.ClanBattle;

namespace Models.Models.ClanBattleCharacterTeamModel
{
	public interface IClanBattleCharacterTeamModel
	{
		bool TryGetTeam(int entityId, out ClanBattleTeamDescription teamDescription);
	}
}
