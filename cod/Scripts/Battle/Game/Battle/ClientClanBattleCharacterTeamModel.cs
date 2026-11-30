using Models.Models.CharacterSlotsModel;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.References.ClanBattle;

namespace Game.Battle
{
	public class ClientClanBattleCharacterTeamModel : IClanBattleCharacterTeamModel
	{
		private readonly ICharacterSlotsModel _characterSlotsModel;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		public ClientClanBattleCharacterTeamModel(ICharacterSlotsModel characterSlotsModel, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel)
		{
		}

		public bool TryGetTeam(int entityId, out ClanBattleTeamDescription teamDescription)
		{
			teamDescription = null;
			return false;
		}
	}
}
