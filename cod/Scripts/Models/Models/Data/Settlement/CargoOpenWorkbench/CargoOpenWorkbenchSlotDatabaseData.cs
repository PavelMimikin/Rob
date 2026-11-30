using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Data.Settlement.CargoOpenWorkbench
{
	public class CargoOpenWorkbenchSlotDatabaseData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CargoDescription> _003CCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryData _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealIdData _003CInventoryRevealId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCumulativePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDynamicLineCount_003Ek__BackingField;

		public IPrimitiveData<CargoDescription> Cargo
		{
			[CompilerGenerated]
			get
			{
				return _003CCargo_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> EndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CEndTs_003Ek__BackingField;
			}
		}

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

		public IPrimitiveData<int> CumulativePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativePoints_003Ek__BackingField;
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
	}
}
