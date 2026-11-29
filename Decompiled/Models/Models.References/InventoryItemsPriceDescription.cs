using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class InventoryItemsPriceDescription : MyEnumItem
{
	public InventoryItemsPrice ItemsPrice { get; }

	public InventoryItemsPriceDescription(string id, int index, InventoryItemsPrice itemsPrice)
		: base(null, 0)
	{
	}
}
