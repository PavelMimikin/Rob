using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class InventoryItemSellPriceModifier : MyEnumItem
{
	public float Modifier { get; }

	public InventoryItemSellPriceModifier(string id, int index, float modifier)
		: base(null, 0)
	{
	}

	public int GetSellPrice(int basePrice)
	{
		return 0;
	}
}
