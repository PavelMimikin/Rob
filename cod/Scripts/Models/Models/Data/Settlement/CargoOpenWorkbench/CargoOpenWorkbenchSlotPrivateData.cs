using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.CargoOpenWorkbench
{
	public class CargoOpenWorkbenchSlotPrivateData : CompositeData
	{
		[CompilerGenerated]
		private readonly InventoryData _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealIdData _003CInventoryRevealId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDynamicLineCount_003Ek__BackingField;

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

		public IPrimitiveData<int> DynamicLineCount
		{
			[CompilerGenerated]
			get
			{
				return _003CDynamicLineCount_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchSlotPrivateData()
		{
		}

		public CargoOpenWorkbenchSlotPrivateData(CargoOpenWorkbenchSlotDatabaseData slotDatabaseData)
		{
		}
	}
}
