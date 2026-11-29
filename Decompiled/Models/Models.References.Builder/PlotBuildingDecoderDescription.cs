using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Builder;

[BinarySerializable]
public class PlotBuildingDecoderDescription : MyEnumItem
{
	public long CastDuration { get; }

	public int DefensePoints { get; }

	public Func<InventoryItemDescription> ItemFunc { get; }

	public PlotBuildingDecoderDescription(string id, int index, int defensePoints, long castDuration, Func<InventoryItemDescription> itemFunc)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetItem()
	{
		return null;
	}
}
