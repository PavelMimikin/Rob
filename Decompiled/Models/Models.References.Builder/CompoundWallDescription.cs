using System;
using System.Collections.Generic;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.DamageZone;
using Models.References.Door;
using Models.References.Inventory;
using Models.References.KinematicObject;
using Models.References.Plot;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Builder;

[BinarySerializable]
public class CompoundWallDescription : MyEnumItem
{
	public CollidersDescription Colliders { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public BoxColliderDescription[] BlockingColliders { get; }

	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription> Doors => null;

	public IReadOnlyList<KinematicObjectsControllerDescription> KinematicObjectsControllers => null;

	public PlotDefenseBlockDescription DefenseBlock { get; }

	public PlotBuildingDefenseSettingsDescription DefenseSettings => null;

	public IReadOnlyList<DamageZoneDescription> DamageZones { get; }

	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public Lazy<IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription>> DoorsCollection { get; }

	public Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> KinematicObjectsControllersCollection { get; }

	public CompoundWallDescription(string id, int index, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, Lazy<IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription>> doorsCollection, Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> kinematicObjectsControllersCollection, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, IReadOnlyList<DamageZoneDescription> damageZones)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetInventoryItem()
	{
		return null;
	}
}
