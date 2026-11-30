using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CryptoFarm
{
	[BinarySerializable]
	public class CryptoWorkbenchEfficiencyUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CResourceDecreaseModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		public float ResourceDecreaseModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CResourceDecreaseModifier_003Ek__BackingField;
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

		public CryptoWorkbenchEfficiencyUpgradeDescription(string id, int index, float resourceDecreaseModifier, Func<InventoryItemDescription> itemFunc)
			: base(null, 0)
		{
		}
	}
}
