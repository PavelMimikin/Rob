using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Cargo
{
	public static class ChargedCargoCollectRewardDescriptions
	{
		private static Enum<ChargedCargoCollectRewardDescription> _enum;

		[CompilerGenerated]
		private static readonly ChargedCargoCollectRewardDescription _003CBushMature1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ChargedCargoCollectRewardDescription _003CBushMature2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ChargedCargoCollectRewardDescription _003CBushMature3_003Ek__BackingField;

		public static ReadOnlyEnum<ChargedCargoCollectRewardDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ChargedCargoCollectRewardDescription BushMature1
		{
			[CompilerGenerated]
			get
			{
				return _003CBushMature1_003Ek__BackingField;
			}
		}

		public static ChargedCargoCollectRewardDescription BushMature2
		{
			[CompilerGenerated]
			get
			{
				return _003CBushMature2_003Ek__BackingField;
			}
		}

		public static ChargedCargoCollectRewardDescription BushMature3
		{
			[CompilerGenerated]
			get
			{
				return _003CBushMature3_003Ek__BackingField;
			}
		}

		private static ChargedCargoCollectRewardDescription New(string id, Func<CargoDescription> cargoForConversion, Func<InventoryItemDescription> rewardItemFunc, int minRewardItemsCount, int maxRewardItemsCount, int bonusRewardMinCount, int bonusRewardMaxCount)
		{
			return null;
		}
	}
}
