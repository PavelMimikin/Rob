using System;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Collection;

[BinarySerializable]
public struct CollectionRequiredItem
{
	public InventoryItemDescription ItemDescription => null;

	public int Count { get; } = 0;

	public InventorySlotDescription Slot => null;

	public Func<InventoryItemDescription> ItemDescriptionFunc { get; } = null;

	public int SlotIndex { get; } = 0;

	public CollectionRequiredItem(Func<InventoryItemDescription> itemDescriptionFunc, int count, int slotIndex)
	{
	}
}
