using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.Data;

public class InventoryData : ReferenceMapData<InventorySlotDescription, InventorySlotData>
{
	public InventoryCellsSizeDescription Description { get; }

	public InventoryData(InventoryCellsSizeDescription description)
		: base((IEnum<InventorySlotDescription>)null, (Func<InventorySlotDescription, InventorySlotData>)null)
	{
	}
}
