using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo
{
	[BinarySerializable]
	public class ChargedCargoCollectRewardDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CargoDescription> _003CCargoForConversionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CRewardItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMinRewardItemsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxRewardItemsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBonusRewardMinCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBonusRewardMaxCount_003Ek__BackingField;

		public Func<CargoDescription> CargoForConversionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoForConversionFunc_003Ek__BackingField;
			}
		}

		public CargoDescription CargoForConversion
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> RewardItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription RewardItem
		{
			get
			{
				return null;
			}
		}

		public int MinRewardItemsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMinRewardItemsCount_003Ek__BackingField;
			}
		}

		public int MaxRewardItemsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxRewardItemsCount_003Ek__BackingField;
			}
		}

		public int BonusRewardMinCount
		{
			[CompilerGenerated]
			get
			{
				return _003CBonusRewardMinCount_003Ek__BackingField;
			}
		}

		public int BonusRewardMaxCount
		{
			[CompilerGenerated]
			get
			{
				return _003CBonusRewardMaxCount_003Ek__BackingField;
			}
		}

		public ChargedCargoCollectRewardDescription(string id, int index, Func<CargoDescription> cargoForConversionFunc, Func<InventoryItemDescription> rewardItemFunc, int minRewardItemsCount, int maxRewardItemsCount, int bonusRewardMinCount, int bonusRewardMaxCount)
			: base(null, 0)
		{
		}
	}
}
