using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CargoInventory;
using References.Attributes;

namespace Models.References.Cargo
{
	[BinarySerializable]
	public class CargoInventoryConfig
	{
		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoInventorySlotDescription> _003CLargestCargoInventorySlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryDescription _003CShelvingMaxSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryDescription _003CVehicleLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryDescription _003CVehicleTrunk_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryDescription _003CBuilderLootPage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryDescription _003CChargeWorkbench_003Ek__BackingField;

		public ReadOnlyEnum<CargoInventorySlotDescription> LargestCargoInventorySlots
		{
			[CompilerGenerated]
			get
			{
				return _003CLargestCargoInventorySlots_003Ek__BackingField;
			}
		}

		public CargoInventoryDescription ShelvingMaxSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingMaxSlots_003Ek__BackingField;
			}
		}

		public CargoInventoryDescription VehicleLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleLoot_003Ek__BackingField;
			}
		}

		public CargoInventoryDescription VehicleTrunk
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleTrunk_003Ek__BackingField;
			}
		}

		public CargoInventoryDescription BuilderLootPage
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilderLootPage_003Ek__BackingField;
			}
		}

		public CargoInventoryDescription ChargeWorkbench
		{
			[CompilerGenerated]
			get
			{
				return _003CChargeWorkbench_003Ek__BackingField;
			}
		}

		public CargoInventoryConfig(ReadOnlyEnum<CargoInventorySlotDescription> largestCargoInventorySlots, CargoInventoryDescription shelvingMaxSlots, CargoInventoryDescription vehicleLoot, CargoInventoryDescription vehicleTrunk, CargoInventoryDescription builderLootPage, CargoInventoryDescription chargeWorkbench)
		{
		}
	}
}
