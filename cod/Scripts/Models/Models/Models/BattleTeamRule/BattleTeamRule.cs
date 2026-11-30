using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.Parties;

namespace Models.Models.BattleTeamRule
{
	public static class BattleTeamRule
	{
		public static bool HasAliveTeammates(int characterId, IParties parties, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
		{
			return false;
		}
	}
}
