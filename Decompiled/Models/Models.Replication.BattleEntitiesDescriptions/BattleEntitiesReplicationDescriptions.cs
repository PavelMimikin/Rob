using Framework.Replication.Enum;
using Models.References;
using Models.References.Location;
using Models.Replication.BattleEntityDescription;

namespace Models.Replication.BattleEntitiesDescriptions;

public class BattleEntitiesReplicationDescriptions : IBattleEntitiesReplicationDescriptions
{
	private readonly Enum<BattleEntityReplicationDescription> _enum;

	public ReadOnlyEnum<BattleEntityReplicationDescription> Enum => null;

	public BattleEntityReplicationDescription Character { get; }

	public BattleEntityReplicationDescription Container { get; }

	public BattleEntityReplicationDescription ContainerInventory { get; }

	public BattleEntityReplicationDescription Loot { get; }

	public BattleEntityReplicationDescription LootInventory { get; }

	public BattleEntityReplicationDescription Door { get; }

	public BattleEntityReplicationDescription LocationKinematicObjectsController { get; }

	public BattleEntityReplicationDescription PlotKinematicObjectsController { get; }

	public BattleEntityReplicationDescription Car { get; }

	public BattleEntityReplicationDescription Helicopter { get; }

	public BattleEntityReplicationDescription BreakableCollidersSet { get; }

	public BattleEntityReplicationDescription Building { get; }

	public BattleEntityReplicationDescription MetalDetector { get; }

	public BattleEntityReplicationDescription CarTrunk { get; }

	public BattleEntityReplicationDescription HelicopterTrunk { get; }

	public BattleEntityReplicationDescription Cargo { get; }

	public BattleEntityReplicationDescription VehicleLoot { get; }

	public BattleEntityReplicationDescription VehicleLootInventory { get; }

	public BattleEntityReplicationDescription StorageInventory { get; }

	public BattleEntityReplicationDescription PlotContainerInventory { get; }

	public BattleEntityReplicationDescription Plot { get; }

	public BattleEntityReplicationDescription CargoOpenWorkbenchSlotInventory { get; }

	public BattleEntityReplicationDescription Grenade { get; }

	public BattleEntityReplicationDescription CargoExchanger { get; }

	public BattleEntityReplicationDescription SettlementCash { get; }

	public BattleEntityReplicationDescription PlotCarTrunk { get; }

	public BattleEntityReplicationDescription PlotHelicopterTrunk { get; }

	public BattleEntityReplicationDescription FurnitureLoot { get; }

	public BattleEntityReplicationDescription FurnitureLootInventory { get; }

	public BattleEntityReplicationDescription BuilderLootInventory { get; }

	public BattleEntityReplicationDescription LocationEventCargo { get; }

	public BattleEntityReplicationDescription CashLootNode { get; }

	public BattleEntityReplicationDescription LocationReplicationGroup { get; }

	public BattleEntityReplicationDescription PlotBuildingDefenseBlock { get; }

	public BattleEntityReplicationDescription HoldingCell { get; }

	public BattleEntityReplicationDescription Buyer { get; }

	public BattleEntityReplicationDescription BuyerInventory { get; }

	public BattleEntityReplicationDescription CopRewardBox { get; }

	public BattleEntityReplicationDescription PlotBuildingCryptoWorkbench { get; }

	public BattleEntityReplicationDescription Roulette { get; }

	public BattleEntityReplicationDescription LocationDefenseBlock { get; }

	public BattleEntityReplicationDescription LocationDefenseBlockPrivate { get; }

	public BattleEntityReplicationDescription PlotLoot { get; }

	public BattleEntityReplicationDescription PersonalRepository { get; }

	public BattleEntityReplicationDescription PoliceBadgeRepository { get; }

	public BattleEntitiesReplicationDescriptions(BattleModeDescription battleMode, BattleSettingsDescription battleSettings, LocationDescription location)
	{
	}

	private BattleEntityReplicationDescription Add(bool condition, string id, int maxCount)
	{
		return null;
	}

	private BattleEntityReplicationDescription Add(string id, int maxCount)
	{
		return null;
	}
}
