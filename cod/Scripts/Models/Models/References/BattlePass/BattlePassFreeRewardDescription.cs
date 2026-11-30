using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.BattlePass
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class BattlePassFreeRewardDescription
	{
		[CompilerGenerated]
		private readonly int _003CPrice_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly InventoryItemWithAmount _003CItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattlePassRandomItemDescription> _003CRandomItemFunc_003Ek__BackingField;

		public int Price
		{
			[CompilerGenerated]
			get
			{
				return _003CPrice_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public InventoryItemWithAmount Item
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CItem_003Ek__BackingField;
			}
		}

		public Func<BattlePassRandomItemDescription> RandomItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomItemFunc_003Ek__BackingField;
			}
		}

		public BattlePassRandomItemDescription RandomItem
		{
			get
			{
				return null;
			}
		}

		public bool IsRandom
		{
			get
			{
				return false;
			}
		}

		public BattlePassFreeRewardDescription(int price, [System.Runtime.CompilerServices.Nullable(2)] InventoryItemWithAmount item, Func<BattlePassRandomItemDescription> randomItemFunc)
		{
		}

		private static BattlePassFreeRewardDescription New(int price, [System.Runtime.CompilerServices.Nullable(2)] InventoryItemWithAmount item, BattlePassRandomItemDescription randomItem)
		{
			return null;
		}

		public static BattlePassFreeRewardDescription Static(int price, InventoryItemDescription item, int amount)
		{
			return null;
		}

		public static BattlePassFreeRewardDescription Random(int price, BattlePassRandomItemDescription randomItem)
		{
			return null;
		}
	}
}
