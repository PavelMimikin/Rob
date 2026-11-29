using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CryptoFarm;

[BinarySerializable]
public class VideoCardDescription : MyEnumItem
{
	public int ResourcePoints { get; }

	public int Power { get; }

	public bool IsBroken => false;

	public Func<InventoryItemDescription> ItemFunc { get; }

	public InventoryItemDescription Item => null;

	public VideoCardDescription(string id, int index, int resourcePoints, int power, Func<InventoryItemDescription> itemFunc)
		: base(null, 0)
	{
	}
}
