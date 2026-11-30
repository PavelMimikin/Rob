using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class BreachConfig
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CShelvingBreachItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CStorageBreachItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CVehicleTrunkBreachItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CBuilderBreachDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRepairDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CVehicleTrunkBreachCastTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CVehicleTrunkBreachDuration_003Ek__BackingField;

		public Func<InventoryItemDescription> ShelvingBreachItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingBreachItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription ShelvingBreachItem
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> StorageBreachItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageBreachItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription StorageBreachItem
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> VehicleTrunkBreachItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleTrunkBreachItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription VehicleTrunkBreachItem
		{
			get
			{
				return null;
			}
		}

		public long BuilderBreachDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilderBreachDuration_003Ek__BackingField;
			}
		}

		public long RepairDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairDuration_003Ek__BackingField;
			}
		}

		public long VehicleTrunkBreachCastTime
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleTrunkBreachCastTime_003Ek__BackingField;
			}
		}

		public long VehicleTrunkBreachDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleTrunkBreachDuration_003Ek__BackingField;
			}
		}

		public BreachConfig(Func<InventoryItemDescription> shelvingBreachItemFunc, Func<InventoryItemDescription> storageBreachItemFunc, Func<InventoryItemDescription> vehicleTrunkBreachItemFunc, long builderBreachDuration, long repairDuration, long vehicleTrunkBreachCastTime, long vehicleTrunkBreachDuration)
		{
		}
	}
}
