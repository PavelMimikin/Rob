using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarSlotDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CarDescription> _003CDefaultCarFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarTrunkDescription> _003CTrunkFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasUpgradeSlots_003Ek__BackingField;

		public Func<CarDescription> DefaultCarFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultCarFunc_003Ek__BackingField;
			}
		}

		public CarDescription DefaultCar
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> InventoryItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription InventoryItem
		{
			get
			{
				return null;
			}
		}

		public Func<CarTrunkDescription> TrunkFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkFunc_003Ek__BackingField;
			}
		}

		public CarTrunkDescription Trunk
		{
			get
			{
				return null;
			}
		}

		public bool HasTrunk
		{
			get
			{
				return false;
			}
		}

		public bool HasUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CHasUpgradeSlots_003Ek__BackingField;
			}
		}

		public CarSlotDescription(string id, int index, Func<CarDescription> defaultCarFunc, Func<InventoryItemDescription> inventoryItemFunc, Func<CarTrunkDescription> trunkFunc, bool hasUpgradeSlots)
			: base(null, 0)
		{
		}
	}
}
