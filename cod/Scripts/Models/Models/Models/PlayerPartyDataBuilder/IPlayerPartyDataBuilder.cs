using System.Collections.Generic;
using Models.Data;
using Models.Data.Party;
using Models.Models.WorldEntities;

namespace Models.Models.PlayerPartyDataBuilder
{
	public interface IPlayerPartyDataBuilder
	{
		PlayerPartyData BuildPartyData(int entityId, BattlePartyData partyData, IEnumerable<int> partyMembers, IDictionary<int, BattleCharacterData> charactersData, IDictionary<int, PlayerBattleData> playersData, WorldEntitiesModel worldEntitiesModel);

		PlayerPartyData BuildSingleMemberPartyData(BattlePartyData partyData);

		PlayerPartyData BuildNoPartyData();

		PlayerPartyData BuildClientData();
	}
}
