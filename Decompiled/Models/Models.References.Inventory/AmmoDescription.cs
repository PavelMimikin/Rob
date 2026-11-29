using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class AmmoDescription : MyEnumItem
{
	public int BasePrice { get; }

	public Func<InventoryItemSellPriceModifier> SellPriceModifierFunc { get; }

	public InventoryItemSellPriceModifier SellPriceModifier => null;

	public int SellPrice => 0;

	public AmmoDescription(string id, int index, int basePrice, Func<InventoryItemSellPriceModifier> sellPriceModifierFunc)
		: base(null, 0)
	{
	}
}
