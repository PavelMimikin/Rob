using System;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.Colliders;
using Models.References.DamageZone;
using Models.References.Door;
using Models.References.Inventory;
using Models.References.KinematicObject;
using Models.References.Plot;

namespace Models.ReferencesProject.Descriptions.CompoundWall;

public static class CompoundWallDescriptions
{
	private static Enum<CompoundWallDescription> _enum;

	public static CompoundWallDescription CompoundWall0 { get; }

	public static CompoundWallDescription CompoundWall1 { get; }

	public static CompoundWallDescription CompoundWall2 { get; }

	public static CompoundWallDescription CompoundWall3 { get; }

	public static ReadOnlyEnum<CompoundWallDescription> Enum => null;

	private static CompoundWallDescription New(string id, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription> doors, IReadOnlyList<KinematicObjectsControllerDescription> kinematicObjectsControllers, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, IReadOnlyList<DamageZoneDescription> damageZones)
	{
		return null;
	}
}
