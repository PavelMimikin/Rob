using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CryptoFarm
{
	[BinarySerializable]
	public class CryptoWorkbenchSpeedupUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CSpeedupModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		public float SpeedupModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupModifier_003Ek__BackingField;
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

		public InventoryItemDescription Item
		{
			get
			{
				return null;
			}
		}

		public CryptoWorkbenchSpeedupUpgradeDescription(string id, int index, float speedupModifier, Func<InventoryItemDescription> itemFunc)
			: base(null, 0)
		{
		}
	}
}
