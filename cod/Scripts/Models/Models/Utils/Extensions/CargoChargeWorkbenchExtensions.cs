using Framework.Replication.Enum;
using Models.Data.Settlement.CargoChargeWorkbench;
using Models.Models.CargoChargeWorkbench;
using Models.Models.EntityIdGenerator;
using Models.Models.SettlementBonus;
using Models.References;
using Models.References.Builder;
using Models.References.Cargo;
using Models.References.CargoChargeWorkbench;
using Models.References.Inventory;
using Models.References.Location;

namespace Models.Utils.Extensions
{
	public static class CargoChargeWorkbenchExtensions
	{
		public static CargoChargeWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		private static CargoChargeWorkbenchUpgradesEntityIds BuildUpgradesEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static CargoChargeWorkbenchModel BuildModel(CargoChargeWorkbenchData data, PlotSlotDescription plotSlotDescription, PlotBuildingCargoChargeWorkbenchSlotDescription plotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchEntityIds cargoChargeWorkbenchEntityIds, OrientedPoint orientedPoint)
		{
			return null;
		}

		private static LocationCargoChargeWorkbenchDescription BuildLocationDescription(CargoChargeWorkbenchDescription description, OrientedPoint orientedPoint, CargoChargeWorkbenchEntityIds entityIds)
		{
			return null;
		}

		public static ReadOnlyEnum<PlotBuildingCargoChargeWorkbenchSlotDescription> BuildPlotBuildingSlotsEnum(ReadOnlyEnum<OutbuildingDescription> outbuildingDescriptions)
		{
			return null;
		}

		public static int GetAssetsValue(CargoChargeWorkbenchModel model)
		{
			return 0;
		}

		public static bool CanPutCargoInWorkbench(CargoDescription cargo, CargoChargeWorkbenchModel cargoChargeWorkbenchModel)
		{
			return false;
		}

		public static bool HasNotChargedCargo(CargoChargeWorkbenchModel cargoChargeWorkbenchModel)
		{
			return false;
		}

		public static bool CanCollectReward(CargoChargeWorkbenchModel cargoChargeWorkbenchModel)
		{
			return false;
		}

		public static bool TryGetMaxPossibleCollectRewardFromCargo(CargoDescription cargo, CargoChargeWorkbenchTypeDescription workbenchType, SettlementBonusModel settlementBonusModel, out InventoryItemDescription item, out int amount)
		{
			item = null;
			amount = default(int);
			return false;
		}

		public static bool HasLootInside(CargoChargeWorkbenchModel cargoChargeWorkbenchModel)
		{
			return false;
		}

		public static bool HasChargedCargoCollectRewardBonus(SettlementBonusModel settlementBonusModel, CargoChargeWorkbenchTypeDescription workbenchTypeDescription, out float bonusRewardProbability)
		{
			bonusRewardProbability = default(float);
			return false;
		}

		public static bool CheckSpawnLootOnSwap(CargoChargeWorkbenchModel cargoChargeWorkbenchModel, CargoChargeWorkbenchDescription newDescription)
		{
			return false;
		}
	}
}
