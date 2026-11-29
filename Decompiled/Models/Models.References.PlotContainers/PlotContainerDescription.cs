using System;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.PlotContainers;

[BinarySerializable]
public class PlotContainerDescription : MyEnumItem
{
	public InventoryCellsSizeDescription InventoryCellsSizeDescription => null;

	public long BreachTime { get; }

	public Func<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionFunc { get; }

	public PlotContainerDescription(string id, int index, Func<InventoryCellsSizeDescription> inventoryCellsSizeDescriptionFunc, long breachTime)
		: base(null, 0)
	{
	}
}
