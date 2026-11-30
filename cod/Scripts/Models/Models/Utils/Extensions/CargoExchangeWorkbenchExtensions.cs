using System.Collections.Generic;
using Framework.Core.Collections;
using Framework.Replication.Enum;
using Models.Data.Settlement.CargoExchangeWorkbench;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoExchangeWorkbenchSlot;
using Models.Models.EntityIdGenerator;
using Models.References.Builder;
using Models.References.CargoExchangeWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Location;

namespace Models.Utils.Extensions
{
	public static class CargoExchangeWorkbenchExtensions
	{
		public static CargoExchangeWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static CargoExchangeWorkbenchModel BuildModel(CargoExchangeWorkbenchData data, PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchDescription cargoExchangeWorkbenchDescription, CargoExchangeWorkbenchEntityIds cargoExchangeWorkbenchEntityIds, OrientedPoint orientedPoint)
		{
			return null;
		}

		private static LocationCargoExchangeWorkbenchDescription BuildLocationDescription(CargoExchangeWorkbenchDescription description, OrientedPoint orientedPoint, CargoExchangeWorkbenchEntityIds entityIds)
		{
			return null;
		}

		public static List<CargoExchangeWorkbenchSlotModel> GetCargoSlotModelsByUpgradeSlot(CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription upgradeSlotDescription, CargoExchangeWorkbenchDescription workbenchDescription, ReadOnly.Dictionary<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotModel> modelSlots)
		{
			return null;
		}

		public static int GetAssetsValue(CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel)
		{
			return 0;
		}

		public static bool AnyWorking(CargoExchangeWorkbenchModel model, long time)
		{
			return false;
		}

		public static bool HasLootInside(CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel)
		{
			return false;
		}

		public static int GetMaxSlots(this CargoExchangeWorkbenchDescription description)
		{
			return 0;
		}

		public static int GetMaxAdditionalSlotsPerUpgrade(ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> cargoExchangeWorkbenchAdditionalSlotUpgradeDescriptions)
		{
			return 0;
		}

		public static ReadOnlyEnum<CargoExchangeWorkbenchSlotDescription> BuildSlotsEnum(ReadOnlyEnum<CargoExchangeWorkbenchDescription> cargoExchangeWorkbenchDescriptions, int maxAdditionalSlots)
		{
			return null;
		}

		public static ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription> BuildSpeedupUpgradeSlotsEnum(ReadOnlyEnum<CargoExchangeWorkbenchDescription> cargoExchangeWorkbenchDescriptions)
		{
			return null;
		}

		public static ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription> BuildAdditionalSlotUpgradeSlotsEnum(ReadOnlyEnum<CargoExchangeWorkbenchDescription> cargoExchangeWorkbenchDescriptions)
		{
			return null;
		}

		public static bool CheckSpawnLootOnSwap(CargoExchangeWorkbenchModel model, CargoExchangeWorkbenchDescription newDescription)
		{
			return false;
		}

		public static bool CheckSpawnLootOnAdditionalSlotUpgradeSwap(IReadOnlyList<CargoExchangeWorkbenchSlotModel> slots, CargoExchangeWorkbenchAdditionalSlotUpgradeDescription newDescription)
		{
			return false;
		}
	}
}
