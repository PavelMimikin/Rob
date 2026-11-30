using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BattlePass
{
	[BinarySerializable]
	public class BattlePassDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CStartTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPremiumCryptoCoinsPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<BattlePassPageDescription> _003CPages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<BattlePassPremiumRewardDescription> _003CStartingRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassPremiumRewardDescription _003CMainReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassRepeatableRewardDescription _003CRepeatableReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<BattlePassFreeRewardDescription> _003CFreeRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CFreeRewardPageIndexes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<BattlePassPremiumRewardDescription> _003CPremiumRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CPremiumRewardPageIndexes_003Ek__BackingField;

		public long StartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CStartTs_003Ek__BackingField;
			}
		}

		public long EndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CEndTs_003Ek__BackingField;
			}
		}

		public int PremiumCryptoCoinsPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CPremiumCryptoCoinsPrice_003Ek__BackingField;
			}
		}

		public IReadOnlyList<BattlePassPageDescription> Pages
		{
			[CompilerGenerated]
			get
			{
				return _003CPages_003Ek__BackingField;
			}
		}

		public IReadOnlyList<BattlePassPremiumRewardDescription> StartingRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CStartingRewards_003Ek__BackingField;
			}
		}

		public BattlePassPremiumRewardDescription MainReward
		{
			[CompilerGenerated]
			get
			{
				return _003CMainReward_003Ek__BackingField;
			}
		}

		public BattlePassRepeatableRewardDescription RepeatableReward
		{
			[CompilerGenerated]
			get
			{
				return _003CRepeatableReward_003Ek__BackingField;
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

		public IReadOnlyList<int> FreeRewardPageIndexes
		{
			[CompilerGenerated]
			get
			{
				return _003CFreeRewardPageIndexes_003Ek__BackingField;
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

		public IReadOnlyList<int> PremiumRewardPageIndexes
		{
			[CompilerGenerated]
			get
			{
				return _003CPremiumRewardPageIndexes_003Ek__BackingField;
			}
		}

		public BattlePassDescription(string id, int index, long startTs, long endTs, int premiumCryptoCoinsPrice, IReadOnlyList<BattlePassPageDescription> pages, IReadOnlyList<BattlePassPremiumRewardDescription> startingRewards, BattlePassPremiumRewardDescription mainReward, BattlePassRepeatableRewardDescription repeatableReward)
			: base(null, 0)
		{
		}
	}
}
