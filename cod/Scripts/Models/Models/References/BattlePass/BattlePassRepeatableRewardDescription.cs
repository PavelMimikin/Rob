using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.BattlePass
{
	[BinarySerializable]
	public class BattlePassRepeatableRewardDescription
	{
		[CompilerGenerated]
		private readonly int _003CPrice_003Ek__BackingField;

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

		public BattlePassRepeatableRewardDescription(int price, Func<BattlePassRandomItemDescription> randomItemFunc)
		{
		}

		public static BattlePassRepeatableRewardDescription New(int price, BattlePassRandomItemDescription randomItem)
		{
			return null;
		}
	}
}
