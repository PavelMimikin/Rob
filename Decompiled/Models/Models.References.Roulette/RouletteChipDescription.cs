using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Roulette;

[BinarySerializable]
public class RouletteChipDescription : MyEnumItem
{
	public int Denomination { get; }

	public Func<InventoryItemDescription> ItemFunc { get; }

	public InventoryItemDescription Item => null;

	public RouletteChipDescription(string id, int index, int denomination, Func<InventoryItemDescription> itemFunc)
		: base(null, 0)
	{
	}
}
