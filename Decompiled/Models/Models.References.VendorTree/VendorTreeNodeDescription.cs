using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.VendorTree;

[BinarySerializable]
public class VendorTreeNodeDescription : MyEnumItem
{
	public Func<InventoryItemDescription> ItemFunc { get; }

	public InventoryItemDescription Item => null;

	public VendorTreeNodeDescription(string id, int index, Func<InventoryItemDescription> itemFunc)
		: base(null, 0)
	{
	}
}
