using System;
using Framework.Replication.Enum;
using Models.Models;
using Models.References.CargoProductionWorkbench;
using Models.References.DefenseBlock;
using Models.References.Inventory;
using Models.References.Realm;
using Models.References.SettlementDatabaseEntity;

namespace Models.References;

public class ReplicationComputedConfig
{
	public int MaxDefensePoints { get; }

	public int MaxPoliceBadgesCount { get; }

	public int MaxVideoCardResourcePoints { get; }

	public int CargoProductionWorkbenchMaxResultCount { get; }

	public int MaxSettlementDatabaseKinematicObjectsControllersCount { get; }

	public int MaxSettlementDatabaseDefenseBlocksCount { get; }

	public ReplicationComputedConfig(global::Models.Models.References references, ReadOnlyEnum<DefenseBlockModuleSlotDescription> defenseModuleSlots)
	{
	}

	private int CalculateMaxDefensePoints(global::Models.Models.References references, ReadOnlyEnum<DefenseBlockModuleSlotDescription> defenseModuleSlots)
	{
		return 0;
	}

	private int CalculateMaxPlotBuildingDefenseBlockBaseDefensePoints(ReadOnlyEnum<DefenseBlockDescription> descriptions)
	{
		return 0;
	}

	private int CalculateMaxSettlementBuildingBonusDefensePoints(RealmVersionedDescriptionValues realmVersions)
	{
		return 0;
	}

	private int CalculateMaxPoliceBadgesCount(ReadOnlyEnum<InventoryItemDescription> items, InventoryCellsSizeDescription characterInventoryCellsSize)
	{
		return 0;
	}

	private int CalculateMaxVideoCardResourcePoints(ReadOnlyEnum<InventoryItemDescription> items)
	{
		return 0;
	}

	private static int CalculateCargoProductionWorkbenchMaxResultCount(ReadOnlyEnum<CargoProductionWorkbenchDescription> workbenches)
	{
		return 0;
	}

	private static int CalculateMaxSettlementDatabaseEntitiesCount(Func<SettlementDatabaseEntitiesDescription, int> getEntitiesCountFunc)
	{
		return 0;
	}
}
