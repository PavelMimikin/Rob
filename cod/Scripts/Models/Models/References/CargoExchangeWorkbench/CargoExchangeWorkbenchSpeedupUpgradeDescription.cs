using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoExchangeWorkbench
{
	[BinarySerializable]
	public class CargoExchangeWorkbenchSpeedupUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSpeedupPercent_003Ek__BackingField;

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

		public float SpeedupPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupPercent_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchSpeedupUpgradeDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, float speedupPercent)
			: base(null, 0)
		{
		}
	}
}
