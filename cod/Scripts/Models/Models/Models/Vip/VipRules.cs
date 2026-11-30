namespace Models.Models.Vip
{
	public static class VipRules
	{
		public static long GetEndTs(long now, long currentEndTs, long durationMs)
		{
			return 0L;
		}

		public static int ApplyBonusPercent(int value, int bonusPercent)
		{
			return 0;
		}

		public static int GetLaunderingSpeedBonusPercent(long vipEndTs, long now)
		{
			return 0;
		}

		public static long GetLaunderingBonusTicks(long vipEndTs, long now, long tickPeriod)
		{
			return 0L;
		}

		public static bool TryGetLaunderingBonusEndTs(long lastTickTs, long now, long vipEndTs, out long bonusEndTs)
		{
			bonusEndTs = default(long);
			return false;
		}

		public static int ApplyCopRewardBonus(int copSalaryAmount, VipModel vipModel, long now)
		{
			return 0;
		}

		public static int ApplyPrisonConversionValueBonus(int realmAssetsValue, bool isVipActive)
		{
			return 0;
		}
	}
}
