using System;
using System.Runtime.CompilerServices;

namespace Game.Global.Analytics
{
	public static class PerformanceMonitoringConfig
	{
		[CompilerGenerated]
		private static readonly TimeSpan _003CUserNetworkWindow_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TimeSpan _003CRegionUserNetworkWindow_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TimeSpan _003CBattleNetworkWindow_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TimeSpan _003CNetworkSampleInterval_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TimeSpan _003CAggregateWindowSeconds_003Ek__BackingField;

		public static TimeSpan UserNetworkWindow
		{
			[CompilerGenerated]
			get
			{
				return _003CUserNetworkWindow_003Ek__BackingField;
			}
		}

		public static TimeSpan RegionUserNetworkWindow
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUserNetworkWindow_003Ek__BackingField;
			}
		}

		public static TimeSpan BattleNetworkWindow
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleNetworkWindow_003Ek__BackingField;
			}
		}

		public static TimeSpan NetworkSampleInterval
		{
			[CompilerGenerated]
			get
			{
				return _003CNetworkSampleInterval_003Ek__BackingField;
			}
		}

		public static TimeSpan AggregateWindowSeconds
		{
			[CompilerGenerated]
			get
			{
				return _003CAggregateWindowSeconds_003Ek__BackingField;
			}
		}

		public static float SessionProbability
		{
			get
			{
				return 0f;
			}
		}

		public static int FramesCountSendEvent
		{
			get
			{
				return 0;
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
