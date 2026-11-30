using System.Collections.Generic;
using Framework.Replication.EnumItem;
using Models.Models.BattlePass;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	public static class BattlePassSkinRules
	{
		private static readonly Dictionary<IEnumItem, long> _skinsEndTs;

		private static bool _wasInit;

		public static bool IsBattlePassSkin(IEnumItem skin)
		{
			return false;
		}

		public static bool IsUnavailableBattlePassSkin(IEnumItem skin, long now)
		{
			return false;
		}

		public static bool TryGetActiveReward(IEnumItem skin, long now, out BattlePassRewardId reward)
		{
			reward = default(BattlePassRewardId);
			return false;
		}

		private static bool TryGetReward(IReadOnlyList<BattlePassPremiumRewardDescription> rewards, BattlePassRewardType type, IEnumItem skin, out BattlePassRewardId reward)
		{
			reward = default(BattlePassRewardId);
			return false;
		}

		private static void FillSkinsEndTs()
		{
		}

		private static void AddSkinEndTs(BattlePassPremiumRewardDescription reward, long endTs)
		{
		}

		private static void AddSkinEndTs(IEnumItem skin, long endTs)
		{
		}
	}
}
