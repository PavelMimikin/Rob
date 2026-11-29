using System;
using Framework.Replication.EnumItem;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.DefenseBlock;

[BinarySerializable]
public class DefenseBlockDefenseModuleDescription : EnumItem
{
	public int DefensePoints { get; }

	public Func<InventoryItemDescription> ItemFunc { get; }

	public DefenseBlockDefenseModuleDescription(string id, int index, int defensePoints, Func<InventoryItemDescription> itemFunc)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetItem()
	{
		return null;
	}
}
