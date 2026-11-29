using System.Collections.Generic;

namespace Models.References.Inventory;

public class EquipPresetDescription
{
	public static readonly List<EquipPresetDescription> Items;

	public InventoryItemDescription Backpack { get; }

	public InventoryItemDescription Vest { get; }

	public InventoryItemDescription Belt { get; }

	public IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> Pockets { get; }

	public IReadOnlyList<InventoryItemWithAmount> InventoryItems { get; }

	public static EquipPresetDescription DevelopStartEquip { get; }

	public static EquipPresetDescription RespawnEquip { get; }

	public static EquipPresetDescription PlaytestStartEquip { get; }

	public static EquipPresetDescription PlaytestRespawnEquip { get; }

	public static EquipPresetDescription ProductionStartEquip { get; }

	public static EquipPresetDescription ProductionRespawnEquip { get; }

	public static EquipPresetDescription PerformanceStartEquip { get; }

	public static EquipPresetDescription PerformanceRespawnEquip { get; }

	private EquipPresetDescription(InventoryItemDescription backpack, InventoryItemDescription vest, InventoryItemDescription belt, IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> pockets, IReadOnlyList<InventoryItemWithAmount> inventoryItems)
	{
	}
}
