using Models.Models.CharacterLaundering;
using Models.Models.Vip;

namespace Models.Models.LaunderingRules
{
	public static class CharacterLaunderingRules
	{
		public static LaunderingState GetState(long now, CharacterLaunderingModel model, VipModel vipModel)
		{
			return default(LaunderingState);
		}

		private static LaunderingState GetStateInternal(long toTs, LaunderingState state, int dirtyByPeriodModifier)
		{
			return default(LaunderingState);
		}

		public static void RefreshState(long now, CharacterLaunderingModel model, VipModel vipModel)
		{
		}

		public static LaunderingState AddDirtyAmount(long now, int amount, CharacterLaunderingModel model, VipModel vipModel)
		{
			return default(LaunderingState);
		}

		public static int LimitCalcClearCash(int dirtyAmount)
		{
			return 0;
		}

		public static long GetTimeToFullyLaunder(int dirtyAmount, VipModel vipModel, long now)
		{
			return 0L;
		}
	}
}
