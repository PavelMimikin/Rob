using System;
using System.Runtime.CompilerServices;

namespace Game.Global.Analytics
{
	public static class GameAnalyticsConfig
	{
		[CompilerGenerated]
		private static readonly TimeSpan _003CSendDelay_003Ek__BackingField;

		public static TimeSpan SendDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CSendDelay_003Ek__BackingField;
			}
		}

		public static float SessionProbability
		{
			get
			{
				return 0f;
			}
		}

		public static int MaxBatchRecordsCount
		{
			get
			{
				return 0;
			}
		}
	}
}
