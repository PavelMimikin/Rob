using Framework.Replication.Enum;
using Models.Models.BattleCharacter;
using Models.Models.CargoInventory;
using Models.Models.CharacterSlotsModel;
using Models.Models.CharacterVehicleTrunkModel;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.InventoryModel;
using Models.Models.Vehicle;
using Models.Models.WorldEntities;
using Models.References.Car.Upgrades;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;

namespace Models.Utils.Extensions.Vehicles
{
	public static class VehicleTrunkExtensions
	{
		public static bool IsVehicleTrunkEmpty(IInventoryModel inventoryModel, CargoInventoryModel cargoInventoryModel)
		{
			return false;
		}

		public static void ClearVehicleTrunk(int vehicleEntityId, WorldEntitiesModel worldEntitiesModel, ChangeVehicleTrunkEmptyFlagModel changeVehicleTrunkEmptyFlagModel)
		{
		}

		public static void UpdateHasCargoAndHasFreeCargoSlot(CargoInventoryModel cargoInventoryModel, VehicleModel vehicleModel)
		{
		}

		public static bool HasRepairAccess(int characterId, VehicleModel vehicleModel, BattleCharacterModel battleCharacterModel, ICharacterSlotsModel characterSlotsModel)
		{
			return false;
		}

		public static bool HasBreachAccess(int characterId, VehicleModel vehicleModel, BattleCharacterModel battleCharacterModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel)
		{
			return false;
		}

		public static bool HasChangeInventoryAccess(int characterId, VehicleModel vehicleModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel)
		{
			return false;
		}

		private static bool HasOwner(VehicleModel vehicleModel)
		{
			return false;
		}

		private static bool IsOwner(int characterId, VehicleModel vehicleModel, ICharacterSlotsModel characterSlotsModel)
		{
			return false;
		}

		private static bool IsOwnerOrSamePartyOrSameClan(int characterId, VehicleModel vehicleModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel)
		{
			return false;
		}

		private static bool TryGetOwnerId(VehicleModel vehicleModel, out long ownerPublicId)
		{
			ownerPublicId = default(long);
			return false;
		}

		private static bool TryGetCharacterPublicId(ICharacterSlotsModel characterSlotsModel, int characterId, out long characterPublicId)
		{
			characterPublicId = default(long);
			return false;
		}

		public static ReadOnlyEnum<TrunkCargoInventoryCarUpgradeSlotDescription> BuildTrunkCargoInventoryUpgradeSlotEnum(ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> vehicleTrunkInventorySettings)
		{
			return null;
		}

		public static ReadOnlyEnum<TrunkInventoryCarUpgradeSlotDescription> BuildTrunkInventoryCarUpgradeSlotEnum(ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> vehicleTrunkInventorySettings)
		{
			return null;
		}

		public static InventoryCellsSizeDescription BuildMaxVehicleTrunkCellsSize(int trunkLineLength, ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> vehicleTrunkInventorySettingsDescriptions)
		{
			return null;
		}

		public static InventoryCellsSizeDescription BuildMaxVehicleLootCellsSize(int trunkLineLength, InventoryCellsSizeDescription vehicleTrunkMax, ReadOnlyEnum<TrunkInventoryCarUpgradeSlotDescription> trunkInventoryCarUpgradeSlots, ReadOnlyEnum<TrunkCargoInventoryCarUpgradeSlotDescription> trunkCargoInventoryCarUpgradeSlots)
		{
			return null;
		}
	}
}
