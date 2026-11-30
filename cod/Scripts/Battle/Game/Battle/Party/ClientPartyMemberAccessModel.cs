using Game.Global.Party;
using Models.Models.BattleConnection;
using Models.Models.CharacterSlotsModel;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.Plot;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;

namespace Game.Battle.Party
{
	public class ClientPartyMemberAccessModel : IPartyMemberAccessModel
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly PartyModel _partyModel;

		private readonly BattleConnectionModel _battleConnectionModel;

		private readonly ICharacterSlotsModel _characterSlotsModel;

		private readonly ISettlementHelperModel _settlementHelperModel;

		public ClientPartyMemberAccessModel(WorldEntitiesModel worldEntitiesModel, PartyModel partyModel, BattleConnectionModel battleConnectionModel, ICharacterSlotsModel characterSlotsModel, ISettlementHelperModel settlementHelperModel)
		{
		}

		public bool HasPlotAccess(int characterId, int targetEntityId)
		{
			return false;
		}

		public bool HasPlotAccess(int characterId, PlotModel plotModel)
		{
			return false;
		}

		public bool HasSettlementLocationEntityAccess(int characterId)
		{
			return false;
		}

		public bool IsSameParty(long firstPublicId, long secondPublicId)
		{
			return false;
		}

		private bool IsPartyContainsMember(long targetMemberPublicId)
		{
			return false;
		}

		private bool IsPartyContainsSettlementOwnerOrPlotOwner()
		{
			return false;
		}
	}
}
