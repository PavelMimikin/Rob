using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.LootNode;

[BinarySerializable]
public class LootNodeLootDescription : MyEnumItem
{
	public int StepsAmountFrom { get; }

	public int StepsAmountTo { get; }

	public int StepItemAmountFrom { get; }

	public int StepItemAmountTo { get; }

	public Func<InventoryItemDescription> ItemFunc { get; }

	public InventoryItemDescription Item => null;

	public LootNodeLootDescription(string id, int index, int stepsAmountFrom, int stepsAmountTo, Func<InventoryItemDescription> itemFunc, int stepItemAmountFrom, int stepItemAmountTo)
		: base(null, 0)
	{
	}
}
