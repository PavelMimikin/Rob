using System;
using System.Collections.Generic;
using Models.References;
using Models.References.Location;
using Models.References.Replication;

namespace Models.Replication.BattleEntityReplicationGridLayerDescription;

public class BattleEntityReplicationGridLayerDescription
{
	private static readonly List<BattleEntityReplicationGridLayerDescription> _enum;

	private readonly Func<BattleModeDescription, LocationDescription, bool> _canBeCreatedInBattle;

	public static IEnumerable<BattleEntityReplicationGridLayerDescription> Enum => null;

	public ReplicationGridLayer Layer { get; }

	public static BattleEntityReplicationGridLayerDescription BattleCharacter { get; }

	public static BattleEntityReplicationGridLayerDescription Loot { get; }

	public static BattleEntityReplicationGridLayerDescription Vehicle { get; }

	public static BattleEntityReplicationGridLayerDescription VehicleLoot { get; }

	public static BattleEntityReplicationGridLayerDescription Grenade { get; }

	public static BattleEntityReplicationGridLayerDescription Container { get; }

	public static BattleEntityReplicationGridLayerDescription Door { get; }

	public static BattleEntityReplicationGridLayerDescription LongRangeKinematicObjects { get; }

	public static BattleEntityReplicationGridLayerDescription ShortRangeKinematicObjects { get; }

	public static BattleEntityReplicationGridLayerDescription BreakableCollidersSet { get; }

	public static BattleEntityReplicationGridLayerDescription Building { get; }

	public static BattleEntityReplicationGridLayerDescription MetalDetector { get; }

	public static BattleEntityReplicationGridLayerDescription Cargo { get; }

	public static BattleEntityReplicationGridLayerDescription Plot { get; }

	public static BattleEntityReplicationGridLayerDescription CargoExchanger { get; }

	public static BattleEntityReplicationGridLayerDescription SettlementCash { get; }

	public static BattleEntityReplicationGridLayerDescription FurnitureLoot { get; }

	public static BattleEntityReplicationGridLayerDescription LocationEventCargo { get; }

	public static BattleEntityReplicationGridLayerDescription LongRangeCashLootNode { get; }

	public static BattleEntityReplicationGridLayerDescription ShortRangeCashLootNode { get; }

	public static BattleEntityReplicationGridLayerDescription LocationReplicationGroup { get; }

	public static BattleEntityReplicationGridLayerDescription HoldingCell { get; }

	public static BattleEntityReplicationGridLayerDescription Buyer { get; }

	public static BattleEntityReplicationGridLayerDescription Roulette { get; }

	public static BattleEntityReplicationGridLayerDescription DefenseBlock { get; }

	public static BattleEntityReplicationGridLayerDescription PlotLoot { get; }

	private BattleEntityReplicationGridLayerDescription(ReplicationGridLayer layer, Func<BattleModeDescription, LocationDescription, bool> canBeCreatedInBattle)
	{
	}

	public bool CanBeCreatedInBattle(BattleModeDescription battleMode, LocationDescription locationDescription)
	{
		return false;
	}
}
