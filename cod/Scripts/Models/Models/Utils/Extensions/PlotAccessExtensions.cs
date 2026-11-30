using Models.Models.BreachStateEntity;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.PlotContainer;
using Models.Models.PlotVehicleModel;
using Models.Models.SettlementHelperModel;
using Models.Models.Shelving;
using Models.Models.StorageBox;
using Models.Models.WorldEntities;

namespace Models.Utils.Extensions
{
	public static class PlotAccessExtensions
	{
		public static bool HasVehicleTrunkAccess(IPlotVehicleModel plotVehicleModel, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		public static bool HasShelvingAccess(ShelvingModel shelvingModel, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		public static bool HasStorageBoxAccess(StorageBoxModel storageBoxModel, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		public static bool HasPlotContainerAccess(PlotContainerModel plotContainerModel, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		public static bool IsOwnerOrPartyAccess(int entityId, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		public static bool IsOwner(int entityId, int characterId, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel)
		{
			return false;
		}

		private static bool IsEntityBreached(BreachStateEntityModel breachStateEntityModel)
		{
			return false;
		}
	}
}
