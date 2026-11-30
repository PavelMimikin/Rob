using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle.Trunk
{
	[BinarySerializable]
	public class VehicleTrunkInventorySettingsDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CInventoryStartLinesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CInventoryUpgradeSlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CInventoryMaxLinesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCargoInventoryStartSlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCargoInventoryUpgradesSlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCargoInventoryMaxSlotsCount_003Ek__BackingField;

		public int InventoryStartLinesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryStartLinesCount_003Ek__BackingField;
			}
		}

		public int InventoryUpgradeSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryUpgradeSlotsCount_003Ek__BackingField;
			}
		}

		public int InventoryMaxLinesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryMaxLinesCount_003Ek__BackingField;
			}
		}

		public int CargoInventoryStartSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryStartSlotsCount_003Ek__BackingField;
			}
		}

		public int CargoInventoryUpgradesSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryUpgradesSlotsCount_003Ek__BackingField;
			}
		}

		public int CargoInventoryMaxSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryMaxSlotsCount_003Ek__BackingField;
			}
		}

		public VehicleTrunkInventorySettingsDescription(string id, int index, int inventoryStartLinesCount, int inventoryUpgradeSlotsCount, int inventoryMaxLinesCount, int cargoInventoryStartSlotsCount, int cargoInventoryUpgradesSlotsCount, int cargoInventoryMaxSlotsCount)
			: base(null, 0)
		{
		}
	}
}
