using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchDescription : MyEnumItem
{
	public CollidersDescription Colliders { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public Vector3 SpawnLootPoint { get; }

	public int SlotsCount { get; }

	public Func<CargoWorkbenchTypeDescription> WorkbenchTypeFunc { get; }

	public CargoWorkbenchTypeDescription WorkbenchType => null;

	public Lazy<IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> AdditionalSlotUpgradesLazy { get; }

	public IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> AdditionalSlotUpgrades => null;

	public Lazy<IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> AvailableSpeedupUpgradeSlotsLazy { get; }

	public IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> AvailableSpeedupUpgradeSlots => null;

	public CargoOpenWorkbenchDescription(string id, int index, CollidersDescription colliders, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, int slotsCount, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, Func<CargoWorkbenchTypeDescription> workbenchTypeFunc, Lazy<IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> additionalSlotUpgradesLazy, Lazy<IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> availableSpeedupUpgradeSlotsLazy)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetInventoryItem()
	{
		return null;
	}
}
