using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MoneyWorkbench
{
	[BinarySerializable]
	public class MoneyWorkbenchSpeedupUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CDirtyCashPerPeriodModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		public float DirtyCashPerPeriodModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyCashPerPeriodModifier_003Ek__BackingField;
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

		public MoneyWorkbenchSpeedupUpgradeDescription(string id, int index, float dirtyCashPerPeriodModifier, Func<InventoryItemDescription> itemFunc)
			: base(null, 0)
		{
		}

		public InventoryItemDescription GetItem()
		{
			return null;
		}
	}
}
