using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoProductionWorkbench;

[BinarySerializable]
public class CargoProductionWorkbenchDescription : MyEnumItem
{
	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public InventoryItemDescription InventoryItem => null;

	public CollidersDescription Colliders { get; }

	public Vector3 InputInteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public Vector3[] InteractPointSlots { get; }

	public Vector3 SpawnLootPoint { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public long ResultTickDuration { get; }

	public int ResultTickCount { get; }

	public Lazy<IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>> AvailableResultWeightsUpgradeSlotsLazy { get; }

	public IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> AvailableResultWeightsUpgradeSlots => null;

	public int ResultCargoSlotsCount => 0;

	public CargoProductionWorkbenchDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, CollidersDescription colliders, Vector3 inputInteractPoint, InteractDescription interactDescription, Vector3[] interactPointSlots, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, long resultTickDuration, int resultTickCount, Lazy<IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>> availableResultWeightsUpgradeSlotsLazy)
		: base(null, 0)
	{
	}
}
