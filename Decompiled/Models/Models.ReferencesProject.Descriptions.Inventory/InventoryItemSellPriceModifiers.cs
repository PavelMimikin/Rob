using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class InventoryItemSellPriceModifiers
{
	private static readonly Enum<InventoryItemSellPriceModifier> _enum;

	public static ReadOnlyEnum<InventoryItemSellPriceModifier> Enum => null;

	public static InventoryItemSellPriceModifier Common { get; }

	public static InventoryItemSellPriceModifier Keys { get; }

	public static InventoryItemSellPriceModifier Drills { get; }

	public static InventoryItemSellPriceModifier CumulativeNotFull { get; }

	public static InventoryItemSellPriceModifier PoliceBadge { get; }

	public static InventoryItemSellPriceModifier Free { get; }

	public static InventoryItemSellPriceModifier GasGrenades { get; }

	public static InventoryItemSellPriceModifier CopRadio { get; }

	public static InventoryItemSellPriceModifier Cash { get; }

	private static InventoryItemSellPriceModifier New(string id, float modifier)
	{
		return null;
	}
}
