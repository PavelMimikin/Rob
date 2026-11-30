using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.BattlePass
{
	[BinarySerializable]
	public class BattlePassPageDescription
	{
		[CompilerGenerated]
		private readonly int _003CUnlockThreshold_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<BattlePassFreeRewardDescription> _003CFreeRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<BattlePassPremiumRewardDescription> _003CPremiumRewards_003Ek__BackingField;

		public int UnlockThreshold
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockThreshold_003Ek__BackingField;
			}
		}

		public IReadOnlyList<BattlePassFreeRewardDescription> FreeRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CFreeRewards_003Ek__BackingField;
			}
		}

		public IReadOnlyList<BattlePassPremiumRewardDescription> PremiumRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CPremiumRewards_003Ek__BackingField;
			}
		}

		public BattlePassPageDescription(int unlockThreshold, IReadOnlyList<BattlePassFreeRewardDescription> freeRewards, IReadOnlyList<BattlePassPremiumRewardDescription> premiumRewards)
		{
		}

		public static BattlePassPageDescription New(int unlockThreshold, IReadOnlyList<BattlePassFreeRewardDescription> freeRewards, IReadOnlyList<BattlePassPremiumRewardDescription> premiumRewards)
		{
			return null;
		}
	}
}
