using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Analytics.GameStart;
using Analytics.Providers;

namespace Game.Global.Analytics
{
	public class AnalyticsGlobalModel
	{
		private const int _sessionIdLength = 6;

		[CompilerGenerated]
		private readonly string _003CSessionId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IFluentAnalyticsProvider _003CPerformanceAnalyticsProvider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IFluentAnalyticsBatchProvider _003CPerformanceBatchAnalyticsProvider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IFluentAnalyticsBatchProvider _003CGameBatchAnalyticsProvider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IFluentAnalyticsBatchProvider _003CNetworkBatchAnalyticsProvider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IFluentAnalyticsProvider _003CClientEventsProvider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<GameStartStep> _003CGameStartStepsSucceeded_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<GameStartStep> _003CGameStartStepsFailed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleReplicationStatsModel _003CBattleReplicationStatsModel_003Ek__BackingField;

		public string SessionId
		{
			[CompilerGenerated]
			get
			{
				return _003CSessionId_003Ek__BackingField;
			}
		}

		public IFluentAnalyticsProvider PerformanceAnalyticsProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceAnalyticsProvider_003Ek__BackingField;
			}
		}

		public IFluentAnalyticsBatchProvider PerformanceBatchAnalyticsProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceBatchAnalyticsProvider_003Ek__BackingField;
			}
		}

		public IFluentAnalyticsBatchProvider GameBatchAnalyticsProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CGameBatchAnalyticsProvider_003Ek__BackingField;
			}
		}

		public IFluentAnalyticsBatchProvider NetworkBatchAnalyticsProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CNetworkBatchAnalyticsProvider_003Ek__BackingField;
			}
		}

		public IFluentAnalyticsProvider ClientEventsProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CClientEventsProvider_003Ek__BackingField;
			}
		}

		public HashSet<GameStartStep> GameStartStepsSucceeded
		{
			[CompilerGenerated]
			get
			{
				return _003CGameStartStepsSucceeded_003Ek__BackingField;
			}
		}

		public HashSet<GameStartStep> GameStartStepsFailed
		{
			[CompilerGenerated]
			get
			{
				return _003CGameStartStepsFailed_003Ek__BackingField;
			}
		}

		public BattleReplicationStatsModel BattleReplicationStatsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleReplicationStatsModel_003Ek__BackingField;
			}
		}

		public AnalyticsGlobalModel(AnalyticsProviders analyticsProviders)
		{
		}

		public void SetUserId(string uid)
		{
		}
	}
}
