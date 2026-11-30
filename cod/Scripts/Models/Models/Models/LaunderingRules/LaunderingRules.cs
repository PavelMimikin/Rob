using System;

namespace Models.Models.LaunderingRules
{
	public static class LaunderingRules
	{
		private const int _maxClearCashAmount = int.MaxValue;

		public static LaunderingState GetState(long now, int dirtyAmount, int cleanAmount, long lastTickTs, int dirtyByPeriodBase, int dirtyByPeriodModifier, long tickPeriod, float dirtyToCleanCashModifier)
		{
			return default(LaunderingState);
		}

		public static LaunderingState GetStateWithoutDirtyAmountBonus(long now, int dirtyAmount, int cleanAmount, long lastTickTs, int dirtyByPeriodBase, int dirtyByPeriodModifier, long tickPeriod, float dirtyToCleanCashModifier)
		{
			return default(LaunderingState);
		}

		private static LaunderingState GetState(long now, int dirtyAmount, int cleanAmount, long lastTickTs, int dirtyByPeriodBase, int dirtyByPeriodModifier, bool useDirtyAmountBonus, long tickPeriod, float dirtyToCleanCashModifier)
		{
			return default(LaunderingState);
		}

		public static int GetBonusByDirtyAmount(int dirtyAmount)
		{
			return 0;
		}

		public static int GetCurrentDirtyCashPerTick(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier)
		{
			return 0;
		}

		public static long GetTicksToFullyLaunder(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier)
		{
			return 0L;
		}

		public static long GetTicksToFullyLaunderWithoutDirtyAmountBonus(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier)
		{
			return 0L;
		}

		public static int GetRestDirtyAmount(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier, long ticks)
		{
			return 0;
		}

		public static int GetRestDirtyAmountWithoutDirtyAmountBonus(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier, long ticks)
		{
			return 0;
		}

		private static ValueTuple<long, int> GetLaunderingProgress(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier, bool useDirtyAmountBonus, long maxTicks)
		{
			return default(ValueTuple<long, int>);
		}

		private static int CalcDirtyCashPerTick(int dirtyByPeriodBase, int bonusPercent)
		{
			return 0;
		}

		private static ValueTuple<int, int> GetBonusAndThreshold(int dirtyAmount)
		{
			return default(ValueTuple<int, int>);
		}

		public static LaunderingState AddDirtyAmount(long now, int amount, LaunderingState oldState, int maxDirtyCashAmount)
		{
			return default(LaunderingState);
		}

		public static bool IsWorking(int dirtyAmount)
		{
			return false;
		}

		public static int LimitCalcClearCash(int dirtyAmount, int limit, float dirtyToCleanCashModifier)
		{
			return 0;
		}
	}
}
