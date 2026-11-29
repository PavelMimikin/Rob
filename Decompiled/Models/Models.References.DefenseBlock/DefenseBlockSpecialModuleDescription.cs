using System;
using Framework.Replication.EnumItem;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.DefenseBlock;

[BinarySerializable]
public class DefenseBlockSpecialModuleDescription : EnumItem
{
	public Func<InventoryItemDescription> ItemFunc { get; }

	public Func<DefenseBlockSpecialModuleTypeDescription> TypeFunc { get; }

	public DefenseBlockSpecialModuleTypeDescription Type => null;

	public DefenseBlockSpecialModuleDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<DefenseBlockSpecialModuleTypeDescription> typeFunc)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetItem()
	{
		return null;
	}
}
