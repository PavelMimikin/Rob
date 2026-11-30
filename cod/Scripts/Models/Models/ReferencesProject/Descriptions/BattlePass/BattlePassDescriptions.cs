using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.BattlePass;

namespace Models.ReferencesProject.Descriptions.BattlePass
{
	public static class BattlePassDescriptions
	{
		private static readonly Enum<BattlePassDescription> _enum;

		[CompilerGenerated]
		private static readonly BattlePassDescription _003CBattlePass1_003Ek__BackingField;

		public static ReadOnlyEnum<BattlePassDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BattlePassDescription BattlePass1
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePass1_003Ek__BackingField;
			}
		}

		private static BattlePassDescription New(string id, long startTs, long endTs, int premiumCryptoCoinsPrice, IReadOnlyList<BattlePassPageDescription> pages, IReadOnlyList<BattlePassPremiumRewardDescription> startingRewards, BattlePassPremiumRewardDescription mainReward, BattlePassRepeatableRewardDescription repeatableReward)
		{
			return null;
		}
	}
}
