using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.Data
{
	public class InventoryData : ReferenceMapData<InventorySlotDescription, InventorySlotData>
	{
		[CompilerGenerated]
		private readonly InventoryCellsSizeDescription _003CDescription_003Ek__BackingField;

		public InventoryCellsSizeDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public InventoryData(InventoryCellsSizeDescription description)
			: base((IEnum<InventorySlotDescription>)null, (Func<InventorySlotDescription, InventorySlotData>)null)
		{
		}
	}
}
