using System;

namespace Game.Global
{
	public static class ConfiscationRule
	{
		public static bool IsActiveByInterval(ConfiscationPopupTime[] timeRanges, long leftTime, long lastShowedInterval)
		{
			return false;
		}

		public static ValueTuple<bool, long> CheckActiveByPosition(ConfiscationPopupTime[] timeRanges, long leftTime, long lastShowedLeftTime)
		{
			return default(ValueTuple<bool, long>);
		}
	}
}
