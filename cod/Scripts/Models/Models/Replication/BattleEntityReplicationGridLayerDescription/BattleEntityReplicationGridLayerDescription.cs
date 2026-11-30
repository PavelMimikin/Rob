using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References;
using Models.References.Location;
using Models.References.Replication;

namespace Models.Replication.BattleEntityReplicationGridLayerDescription
{
	public class BattleEntityReplicationGridLayerDescription
	{
		private static readonly List<BattleEntityReplicationGridLayerDescription> _enum;

		private readonly Func<BattleModeDescription, LocationDescription, bool> _canBeCreatedInBattle;

		[CompilerGenerated]
		private readonly ReplicationGridLayer _003CLayer_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CBattleCharacter_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CLoot_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CVehicleLoot_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CGrenade_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CContainer_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CDoor_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CLongRangeKinematicObjects_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CShortRangeKinematicObjects_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CBreakableCollidersSet_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CBuilding_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CMetalDetector_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CCargo_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CPlot_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CCargoExchanger_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CSettlementCash_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CFurnitureLoot_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CLocationEventCargo_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CLongRangeCashLootNode_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CShortRangeCashLootNode_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CLocationReplicationGroup_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CHoldingCell_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CBuyer_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CRoulette_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CDefenseBlock_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleEntityReplicationGridLayerDescription _003CPlotLoot_003Ek__BackingField;

		public static IEnumerable<BattleEntityReplicationGridLayerDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public ReplicationGridLayer Layer
		{
			[CompilerGenerated]
			get
			{
				return _003CLayer_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription BattleCharacter
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleCharacter_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription Loot
		{
			[CompilerGenerated]
			get
			{
				return _003CLoot_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription Vehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicle_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription VehicleLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleLoot_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription Grenade
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenade_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription Container
		{
			[CompilerGenerated]
			get
			{
				return _003CContainer_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription Door
		{
			[CompilerGenerated]
			get
			{
				return _003CDoor_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription LongRangeKinematicObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CLongRangeKinematicObjects_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription ShortRangeKinematicObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CShortRangeKinematicObjects_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription BreakableCollidersSet
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableCollidersSet_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription Building
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilding_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription MetalDetector
		{
			[CompilerGenerated]
			get
			{
				return _003CMetalDetector_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription Cargo
		{
			[CompilerGenerated]
			get
			{
				return _003CCargo_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription Plot
		{
			[CompilerGenerated]
			get
			{
				return _003CPlot_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription CargoExchanger
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchanger_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription SettlementCash
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementCash_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription FurnitureLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CFurnitureLoot_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription LocationEventCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationEventCargo_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription LongRangeCashLootNode
		{
			[CompilerGenerated]
			get
			{
				return _003CLongRangeCashLootNode_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription ShortRangeCashLootNode
		{
			[CompilerGenerated]
			get
			{
				return _003CShortRangeCashLootNode_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription LocationReplicationGroup
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationReplicationGroup_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription HoldingCell
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldingCell_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription Buyer
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyer_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription Roulette
		{
			[CompilerGenerated]
			get
			{
				return _003CRoulette_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription DefenseBlock
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlock_003Ek__BackingField;
			}
		}

		public static BattleEntityReplicationGridLayerDescription PlotLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotLoot_003Ek__BackingField;
			}
		}

		private BattleEntityReplicationGridLayerDescription(ReplicationGridLayer layer, Func<BattleModeDescription, LocationDescription, bool> canBeCreatedInBattle)
		{
		}

		public bool CanBeCreatedInBattle(BattleModeDescription battleMode, LocationDescription locationDescription)
		{
			return false;
		}
	}
}
