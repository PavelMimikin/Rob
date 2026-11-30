using System;
using System.Runtime.CompilerServices;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Inventory;
using Models.Utils.EnumItem;

namespace Models.References.Car.Upgrades
{
	public abstract class CarUpgradeDescription : MyEnumItem, ICarUpgradeDescription
	{
		[CompilerGenerated]
		private readonly CarUpgradesHolderTypeDescription _003CHolderType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		public InventoryItemDescription Item
		{
			get
			{
				return null;
			}
		}

		public CarUpgradesHolderTypeDescription HolderType
		{
			[CompilerGenerated]
			get
			{
				return _003CHolderType_003Ek__BackingField;
			}
		}

		public Func<InventoryItemDescription> ItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemFunc_003Ek__BackingField;
			}
		}

		protected CarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, CarUpgradesHolderTypeDescription holderType)
			: base(null, 0)
		{
		}
	}
}
