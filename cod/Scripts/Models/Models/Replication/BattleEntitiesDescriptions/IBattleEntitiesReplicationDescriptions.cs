using Framework.Replication.Enum;
using Models.Replication.BattleEntityDescription;

namespace Models.Replication.BattleEntitiesDescriptions
{
	public interface IBattleEntitiesReplicationDescriptions
	{
		ReadOnlyEnum<BattleEntityReplicationDescription> Enum { get; }

		BattleEntityReplicationDescription Character { get; }

		BattleEntityReplicationDescription Container { get; }

		BattleEntityReplicationDescription ContainerInventory { get; }

		BattleEntityReplicationDescription Loot { get; }

		BattleEntityReplicationDescription LootInventory { get; }

		BattleEntityReplicationDescription Door { get; }

		BattleEntityReplicationDescription LocationKinematicObjectsController { get; }

		BattleEntityReplicationDescription PlotKinematicObjectsController { get; }

		BattleEntityReplicationDescription Car { get; }

		BattleEntityReplicationDescription Helicopter { get; }

		BattleEntityReplicationDescription BreakableCollidersSet { get; }

		BattleEntityReplicationDescription Building { get; }

		BattleEntityReplicationDescription MetalDetector { get; }

		BattleEntityReplicationDescription CarTrunk { get; }

		BattleEntityReplicationDescription HelicopterTrunk { get; }

		BattleEntityReplicationDescription Cargo { get; }

		BattleEntityReplicationDescription VehicleLoot { get; }

		BattleEntityReplicationDescription VehicleLootInventory { get; }

		BattleEntityReplicationDescription StorageInventory { get; }

		BattleEntityReplicationDescription PlotContainerInventory { get; }

		BattleEntityReplicationDescription Plot { get; }

		BattleEntityReplicationDescription CargoOpenWorkbenchSlotInventory { get; }

		BattleEntityReplicationDescription Grenade { get; }

		BattleEntityReplicationDescription CargoExchanger { get; }

		BattleEntityReplicationDescription SettlementCash { get; }

		BattleEntityReplicationDescription PlotCarTrunk { get; }

		BattleEntityReplicationDescription PlotHelicopterTrunk { get; }

		BattleEntityReplicationDescription FurnitureLoot { get; }

		BattleEntityReplicationDescription FurnitureLootInventory { get; }

		BattleEntityReplicationDescription BuilderLootInventory { get; }

		BattleEntityReplicationDescription LocationEventCargo { get; }

		BattleEntityReplicationDescription CashLootNode { get; }

		BattleEntityReplicationDescription LocationReplicationGroup { get; }

		BattleEntityReplicationDescription PlotBuildingDefenseBlock { get; }

		BattleEntityReplicationDescription HoldingCell { get; }

		BattleEntityReplicationDescription Buyer { get; }

		BattleEntityReplicationDescription BuyerInventory { get; }

		BattleEntityReplicationDescription CopRewardBox { get; }

		BattleEntityReplicationDescription PlotBuildingCryptoWorkbench { get; }

		BattleEntityReplicationDescription Roulette { get; }

		BattleEntityReplicationDescription LocationDefenseBlock { get; }

		BattleEntityReplicationDescription LocationDefenseBlockPrivate { get; }

		BattleEntityReplicationDescription PlotLoot { get; }

		BattleEntityReplicationDescription PersonalRepository { get; }

		BattleEntityReplicationDescription PoliceBadgeRepository { get; }
	}
}
