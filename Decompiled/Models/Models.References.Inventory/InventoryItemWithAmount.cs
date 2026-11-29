using System;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class InventoryItemWithAmount
{
	public int Amount { get; }

	public Func<InventoryItemDescription> DescriptionFunc { get; }

	public InventoryItemDescription Description => null;

	public InventoryItemWithAmount(Func<InventoryItemDescription> descriptionFunc, int amount)
	{
	}

	public static InventoryItemWithAmount New(InventoryItemDescription description, int amount)
	{
		return null;
	}

	public static InventoryItemWithAmount New(InventoryItemDescription description)
	{
		return null;
	}
}
