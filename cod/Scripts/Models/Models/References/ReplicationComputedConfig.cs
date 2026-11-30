using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.Models;
using Models.References.CargoProductionWorkbench;
using Models.References.DefenseBlock;
using Models.References.Inventory;
using Models.References.Realm;
using Models.References.SettlementDatabaseEntity;

namespace Models.References
{
	public class ReplicationComputedConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxDefensePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxPoliceBadgesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxVideoCardResourcePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCargoProductionWorkbenchMaxResultCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxSettlementDatabaseKinematicObjectsControllersCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxSettlementDatabaseDefenseBlocksCount_003Ek__BackingField;

		public int MaxDefensePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDefensePoints_003Ek__BackingField;
			}
		}

		public int MaxPoliceBadgesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxPoliceBadgesCount_003Ek__BackingField;
			}
		}

		public int MaxVideoCardResourcePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxVideoCardResourcePoints_003Ek__BackingField;
			}
		}

		public int CargoProductionWorkbenchMaxResultCount
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchMaxResultCount_003Ek__BackingField;
			}
		}

		public int MaxSettlementDatabaseKinematicObjectsControllersCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSettlementDatabaseKinematicObjectsControllersCount_003Ek__BackingField;
			}
		}

		public int MaxSettlementDatabaseDefenseBlocksCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSettlementDatabaseDefenseBlocksCount_003Ek__BackingField;
			}
		}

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
}
