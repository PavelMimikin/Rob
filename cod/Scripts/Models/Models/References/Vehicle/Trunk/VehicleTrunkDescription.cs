using System;
using System.Runtime.CompilerServices;
using Models.References.CargoInventory;
using Models.References.Inventory;
using Models.Utils.EnumItem;

namespace Models.References.Vehicle.Trunk
{
	public abstract class VehicleTrunkDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryCellsSizeDescription> _003CInventoryFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryDescription _003CCargoInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleTrunkInventorySettingsDescription> _003CInventorySettingsFunc_003Ek__BackingField;

		public Func<InventoryCellsSizeDescription> InventoryFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryFunc_003Ek__BackingField;
			}
		}

		public InventoryCellsSizeDescription Inventory
		{
			get
			{
				return null;
			}
		}

		public CargoInventoryDescription CargoInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventory_003Ek__BackingField;
			}
		}

		public Func<VehicleTrunkInventorySettingsDescription> InventorySettingsFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInventorySettingsFunc_003Ek__BackingField;
			}
		}

		public VehicleTrunkInventorySettingsDescription InventorySettings
		{
			get
			{
				return null;
			}
		}

		public VehicleTrunkDescription(string id, int index, Func<InventoryCellsSizeDescription> inventoryFunc, CargoInventoryDescription cargoInventory, Func<VehicleTrunkInventorySettingsDescription> inventorySettingsFunc)
			: base(null, 0)
		{
		}
	}
}
