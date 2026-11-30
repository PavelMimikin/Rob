using Models.Models.CharacterSlotsModel;
using Models.Models.Parties;
using Models.Models.Party;
using Models.Models.Plot;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;

namespace Models.Models.IPartyMemberAccessModel
{
	public class PartyMemberAccessModel : IPartyMemberAccessModel
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly IParties _parties;

		private readonly ICharacterSlotsModel _characterSlotsModel;

		private readonly ISettlementHelperModel _settlementHelperModel;

		public PartyMemberAccessModel(WorldEntitiesModel worldEntitiesModel, IParties parties, ICharacterSlotsModel characterSlotsModel, ISettlementHelperModel settlementHelperModel)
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

		private bool TryGetParty(long publicId, out PartyModel partyModel)
		{
			partyModel = null;
			return false;
		}

		private bool IsPartyContainsMember(PartyModel partyModel, long targetMemberPublicId)
		{
			return false;
		}

		private bool IsPartyContainsSettlementOwnerOrPlotOwner(PartyModel partyModel)
		{
			return false;
		}
	}
}
