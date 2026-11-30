using System.Collections.Generic;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Data.Car;
using Models.Models.CarSpawnUpgradesInfo;
using Models.Models.CarTireFrictionSettings;
using Models.Models.CarTransmissionSettings;
using Models.Models.CarTrunkInventoryUpgradeSlotsModel;
using Models.Models.CarUpgradesSettings;
using Models.Models.CarUpgradesSlots;
using Models.Models.PlayerBattle;
using Models.Models.PlotCarModel;
using Models.Models.PrimitiveModel;
using Models.Models.WorldEntities;
using Models.References.Car;
using Models.References.Car.CarTypes;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Utils.Extensions.Vehicles.Car
{
	public static class CarUpgradesExtension
	{
		public static float GetForwardMaxVelocityWithUpgrades(CarHandling handling, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots)
		{
			return 0f;
		}

		public static float GetForwardMaxVelocityWithoutUpgrades(CarHandling handling)
		{
			return 0f;
		}

		public static float GetForwardDriveForceAcceleration(CarTransmissionSettingsModel transmissionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots)
		{
			return 0f;
		}

		public static float GetFWLongFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots)
		{
			return 0f;
		}

		public static float GetFWLatFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots)
		{
			return 0f;
		}

		public static float GetBWLongFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots)
		{
			return 0f;
		}

		public static float GetBWLatFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots)
		{
			return 0f;
		}

		public static float GetFWBlockFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots)
		{
			return 0f;
		}

		public static float GetBWBlockFrictionStiffness(CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots)
		{
			return 0f;
		}

		public static void CollectItemsAndUnsetUpgradeSlots(CarUpgradesSlotsModel upgradesSlotsModel, List<InventoryItem> items)
		{
		}

		private static void CollectCarUpgradeSlotItemAndUnsetSlot<TSlot, TUpgrade>(ICarTrunkInventoryUpgradeSlotsModel<TSlot, TUpgrade> slotsModel, List<InventoryItem> items) where TUpgrade : ICarUpgradeDescription
		{
		}

		private static void CollectCarUpgradeSlotItemAndUnsetSlot<T>(IPrimitiveModel<T> slotModel, List<InventoryItem> items) where T : ICarUpgradeDescription
		{
		}

		public static bool TryGetCarUpgradeType(InventoryItemDescription item, out CarUpgradeType carUpgradeType)
		{
			carUpgradeType = default(CarUpgradeType);
			return false;
		}

		public static bool TryGetCarUpgradeDescription(InventoryItemDescription item, out CarUpgradeDescription carUpgradeDescription)
		{
			carUpgradeDescription = null;
			return false;
		}

		public static int GetAssetsValue(CarUpgradesSlotsModel upgradesSlotsModel)
		{
			return 0;
		}

		private static int GetCarUpgradeSlotAssetValue<TSlot, TUpgrade>(ICarTrunkInventoryUpgradeSlotsModel<TSlot, TUpgrade> upgradeSlotsModel) where TUpgrade : CarUpgradeDescription
		{
			return 0;
		}

		private static int GetCarUpgradeSlotAssetValue<T>(IPrimitiveModel<T> upgradeSlotModel) where T : CarUpgradeDescription
		{
			return 0;
		}

		public static int GetAdditionalInventoryLines(this CarUpgradesSlotsModel upgradesSlotsModel)
		{
			return 0;
		}

		public static int GetAdditionalCargoInventorySlots(this CarUpgradesSlotsModel upgradesSlotsModel)
		{
			return 0;
		}

		public static void UpdateAdditionalInventorySlotsAndLines(this CarUpgradesSlotsModel upgradesSlotsModel, IPrimitiveModel<int> inventoryAdditionalLines, IPrimitiveModel<int> cargoInventoryAdditionalSlots)
		{
		}

		public static void Clear(this CarUpgradesSlotsModel upgradesSlotsModel, IPlotCarModel plotCarModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public static bool ClearUnavailable(this CarUpgradesSlotsModel upgradesSlotsModel, CarDescription carDescription)
		{
			return false;
		}

		public static void ClearUnavailable(this CarUpgradesSlotsModel upgradesSlotsModel, IPlotCarModel plotCarModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		private static bool ClearSlotsFrom<TCarUpgradeSlotDescription, TCarUpgradeDescription>(ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> slotsModel, ReadOnlyEnum<TCarUpgradeSlotDescription> slotDescriptions, int firstSlotIndex) where TCarUpgradeSlotDescription : class, IEnumItem where TCarUpgradeDescription : class
		{
			return false;
		}

		public static bool CanCarUseUpgradesHolder(ICarUpgradeDescription carUpgradeDescription, PlayerBattleModel playerBattleModel, int carEntityId)
		{
			return false;
		}

		public static bool TryGetCarUpgradesData(WorldEntitiesModel worldEntitiesModel, int entityId, out CarUpgradesSlotsModel upgradesSlotsModel, out UpgradesSlotsSource upgradesSlotsSource, out CarDescription carDescription)
		{
			upgradesSlotsModel = null;
			upgradesSlotsSource = default(UpgradesSlotsSource);
			carDescription = null;
			return false;
		}

		private static bool TryGetUpgradeSlots(WorldEntitiesModel worldEntitiesModel, int entityId, out CarUpgradesSlotsModel upgradesSlotsModel, out UpgradesSlotsSource upgradesSlotsSource)
		{
			upgradesSlotsModel = null;
			upgradesSlotsSource = default(UpgradesSlotsSource);
			return false;
		}

		private static bool TryGetCarDescription(WorldEntitiesModel worldEntitiesModel, int entityId, out CarDescription carDescription)
		{
			carDescription = null;
			return false;
		}

		public static void SetCarUpgradesData(CarUpgradesSlotsData data, CarUpgradesInfo info)
		{
		}

		public static CarUpgradesInfo GetCarUpgradesInfoFromData(CarUpgradesSlotsData data)
		{
			return null;
		}

		public static CarUpgradesInfo GetDefaultCarUpgradesInfo()
		{
			return null;
		}

		public static void SetUpgrades(CarUpgradesSlotsModel slotsModel, CarUpgradesInfo info)
		{
		}
	}
}
