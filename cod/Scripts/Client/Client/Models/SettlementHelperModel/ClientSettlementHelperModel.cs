using Models.Models.CharacterSlotsModel;
using Models.Models.Settlement;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using Models.References;

namespace Client.Models.SettlementHelperModel
{
	public class ClientSettlementHelperModel : ISettlementHelperModel
	{
		private readonly SettlementModel _settlementModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly ICharacterSlotsModel _characterSlotsModel;

		public ClientSettlementHelperModel(SettlementModel settlementModel, WorldEntitiesModel worldEntitiesModel, ICharacterSlotsModel characterSlotsModel)
		{
		}

		public bool IsOwnerByEntityId(PlotSlotDescription plotSlotDescription, int characterEntityId)
		{
			return false;
		}

		public bool HaveAccessEntity(int entityId, long publicId)
		{
			return false;
		}

		public bool IsSettlementPlotOwner(long publicId)
		{
			return false;
		}

		public bool IsSettlementHasOwner()
		{
			return false;
		}

		public bool IsSettlementOwner(int characterEntityId)
		{
			return false;
		}

		public bool IsSettlementOwner(long publicId)
		{
			return false;
		}

		public bool IsSettlementOwnerOrPlotOwner(int characterEntityId)
		{
			return false;
		}

		public bool IsSettlementOwnerOrPlotOwner(long publicId)
		{
			return false;
		}

		public bool IsSectorHasOwner()
		{
			return false;
		}

		public bool IsCentralSectorHasOwner()
		{
			return false;
		}
	}
}
