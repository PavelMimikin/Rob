using System.Runtime.CompilerServices;
using Framework.Replication.Data;

namespace Models.Data.Settlement.PlotContainer
{
	public class PlotContainerInventoryData : CompositeData
	{
		[CompilerGenerated]
		private readonly InventoryData _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealIdData _003CInventoryRevealId_003Ek__BackingField;

		public InventoryData Inventory
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory_003Ek__BackingField;
			}
		}

		public InventoryRevealIdData InventoryRevealId
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryRevealId_003Ek__BackingField;
			}
		}

		public PlotContainerInventoryData()
		{
		}

		public PlotContainerInventoryData(InventoryData inventory, InventoryRevealIdData inventoryRevealIdData)
		{
		}
	}
}
