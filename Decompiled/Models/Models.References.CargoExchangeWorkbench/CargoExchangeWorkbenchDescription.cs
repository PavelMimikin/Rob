using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.CargoOpenWorkbench;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoExchangeWorkbench;

[BinarySerializable]
public class CargoExchangeWorkbenchDescription : MyEnumItem
{
	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public InventoryItemDescription InventoryItem => null;

	public int BaseSlotsCount { get; }

	public int SpeedupUpgradeSlotsCount { get; }

	public int AdditionalSlotUpgradeSlotsCount { get; }

	public CollidersDescription Colliders { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public Vector3 SpawnLootPoint { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public Func<CargoWorkbenchTypeDescription> WorkbenchTypeFunc { get; }

	public CargoWorkbenchTypeDescription WorkbenchType => null;

	public CargoExchangeWorkbenchDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, int baseSlotsCount, int speedupUpgradeSlotsCount, int additionalSlotUpgradeSlotsCount, CollidersDescription colliders, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, Func<CargoWorkbenchTypeDescription> workbenchTypeFunc)
		: base(null, 0)
	{
	}
}
