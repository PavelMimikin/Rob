using Models.Models.LaunderingCable;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.Plot;

namespace Models.Models.LaunderingRules
{
	public static class MoneyWorkbenchRules
	{
		public static LaunderingState GetState(long now, IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses bonuses)
		{
			return default(LaunderingState);
		}

		public static LaunderingState GetState(long now, IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses bonuses, int modifierPercentOffset)
		{
			return default(LaunderingState);
		}

		private static LaunderingState GetStateInternal(long toTs, LaunderingState state, int dirtyByPeriodModifier)
		{
			return default(LaunderingState);
		}

		public static LaunderingState AddDirtyAmount(long now, int amount, IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses launderingBonuses)
		{
			return default(LaunderingState);
		}

		public static int LimitCalcClearCash(int dirtyAmount, int limit)
		{
			return 0;
		}

		public static int GetTotalModifierPercent(IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses bonuses, long now)
		{
			return 0;
		}

		public static int GetCurrentDirtyCashPerTick(int dirtyAmount, IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses bonuses, long now)
		{
			return 0;
		}

		public static long GetTimeToFullyLaunder(int dirtyAmount, IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses bonuses, long now)
		{
			return 0L;
		}

		public static float GetDirtyCashPerPeriodUpgradesModifier(IMoneyWorkbenchModel model)
		{
			return 0f;
		}

		public static int GetLaunderingCablePenalty(IMoneyWorkbenchModel model)
		{
			return 0;
		}

		public static void CutLaunderingCable(long now, PlotModel plotModel, LaunderingCableModel cableModel)
		{
		}

		public static void RepairLaunderingCable(long now, PlotModel plotModel, LaunderingCableModel cableModel)
		{
		}

		public static bool TrySyncVip(long now, PlotModel plotModel, long vipEndTs)
		{
			return false;
		}

		public static void RefreshMoneyWorkbenchState(long now, PlotModel plotModel)
		{
		}
	}
}
