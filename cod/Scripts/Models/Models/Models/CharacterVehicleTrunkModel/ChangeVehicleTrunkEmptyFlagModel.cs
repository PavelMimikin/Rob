using Models.Models.OccupiedCharacterSlots;
using Models.Models.PrimitiveModel;
using Models.Models.VehicleTrunkInventories;
using Models.Models.WorldEntities;

namespace Models.Models.CharacterVehicleTrunkModel
{
	public class ChangeVehicleTrunkEmptyFlagModel
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly OccupiedCharacterSlotsModel _occupiedCharacterSlotsModel;

		public ChangeVehicleTrunkEmptyFlagModel(WorldEntitiesModel worldEntitiesModel, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel)
		{
		}

		public void UpdateVehicleTrunkIsEmptyFlag(VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel)
		{
		}

		public void SetVehicleTrunkIsEmptyFlag(VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel, bool value)
		{
		}

		public void SetVehicleTrunkIsEmptyFlag(IPrimitiveModel<bool> isTrunkEmptyModel, bool value)
		{
		}

		private bool TryGetVehicleEmptyFlagModel(VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel, out IPrimitiveModel<bool> isTrunkEmptyModel)
		{
			isTrunkEmptyModel = null;
			return false;
		}
	}
}
