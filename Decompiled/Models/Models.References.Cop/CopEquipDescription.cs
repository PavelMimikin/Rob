using System;
using System.Collections.Generic;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Cop;

[BinarySerializable]
public class CopEquipDescription
{
	public Func<InventoryItemDescription> PrimaryWeaponFunc { get; }

	public InventoryItemDescription PrimaryWeapon => null;

	public Func<InventoryItemDescription> SecondaryWeaponFunc { get; }

	public InventoryItemDescription SecondaryWeapon => null;

	public Func<InventoryItemDescription> BackpackFunc { get; }

	public InventoryItemDescription Backpack => null;

	public Func<InventoryItemDescription> VestFunc { get; }

	public InventoryItemDescription Vest => null;

	public Func<InventoryItemDescription> BeltFunc { get; }

	public InventoryItemDescription Belt => null;

	public IReadOnlyList<InventoryItemWithAmount> InventoryItems { get; }

	public Lazy<IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount>> PocketItemsLazy { get; }

	public IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> PocketItems => null;

	public CopEquipDescription(Func<InventoryItemDescription> primaryWeaponFunc, Func<InventoryItemDescription> secondaryWeaponFunc, Func<InventoryItemDescription> backpackFunc, Func<InventoryItemDescription> vestFunc, Func<InventoryItemDescription> beltFunc, IReadOnlyList<InventoryItemWithAmount> inventoryItems, Lazy<IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount>> pocketItemsLazy)
	{
	}

	public static CopEquipDescription New(InventoryItemDescription primaryWeapon, InventoryItemDescription secondaryWeapon, InventoryItemDescription backpack, InventoryItemDescription vest, InventoryItemDescription belt, IReadOnlyList<InventoryItemWithAmount> inventoryItems, IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> pocketItems)
	{
		return null;
	}
}
