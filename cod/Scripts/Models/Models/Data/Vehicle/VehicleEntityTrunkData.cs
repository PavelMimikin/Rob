using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Vehicle.Trunk;

namespace Models.Data.Vehicle
{
	public abstract class VehicleEntityTrunkData : CompositeData
	{
		[CompilerGenerated]
		private readonly VehicleTrunkDescription _003CDescription_003Ek__BackingField;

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

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerClanTag_003Ek__BackingField;

		public VehicleTrunkDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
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

		public IPrimitiveData<string> OwnerNickname
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerNickname_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> OwnerClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerClanTag_003Ek__BackingField;
			}
		}

		protected VehicleEntityTrunkData(VehicleTrunkDescription description)
		{
		}
	}
}
