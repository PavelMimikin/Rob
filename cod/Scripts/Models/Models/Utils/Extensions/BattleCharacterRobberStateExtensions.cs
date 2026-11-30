using Models.Models.BattleCharacter;
using Models.Models.Party;
using Models.Models.WorldEntities;

namespace Models.Utils.Extensions
{
	public static class BattleCharacterRobberStateExtensions
	{
		public static bool IsBattleCharacterAvailableForBecomeRobber(BattleCharacterModel battleCharacter)
		{
			return false;
		}

		public static bool IsPartyAvailableForBecomeRobber(PartyModel partyModel, WorldEntitiesModel worldEntitiesModel)
		{
			return false;
		}
	}
}
