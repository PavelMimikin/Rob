using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Vehicle
{
	public class VehicleTrunkData : CompositeData
	{
		[CompilerGenerated]
		private readonly InventoryData _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealIdData _003CInventoryRevealId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryData _003CCargoInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CInventoryAdditionalLines_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCargoInventoryAdditionalSlots_003Ek__BackingField;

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

		public CargoInventoryData CargoInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventory_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> InventoryAdditionalLines
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryAdditionalLines_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CargoInventoryAdditionalSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryAdditionalSlots_003Ek__BackingField;
			}
		}
	}
}
