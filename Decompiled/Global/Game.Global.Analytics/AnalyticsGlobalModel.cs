using System.Collections.Generic;
using Analytics.GameStart;
using Analytics.Providers;

namespace Game.Global.Analytics;

public class AnalyticsGlobalModel
{
	private const int _sessionIdLength = 6;

	public string SessionId { get; }

	public IFluentAnalyticsProvider PerformanceAnalyticsProvider { get; }

	public IFluentAnalyticsBatchProvider PerformanceBatchAnalyticsProvider { get; }

	public IFluentAnalyticsBatchProvider GameBatchAnalyticsProvider { get; }

	public IFluentAnalyticsBatchProvider NetworkBatchAnalyticsProvider { get; }

	public IFluentAnalyticsProvider ClientEventsProvider { get; }

	public HashSet<GameStartStep> GameStartStepsSucceeded { get; }

	public HashSet<GameStartStep> GameStartStepsFailed { get; }

	public BattleReplicationStatsModel BattleReplicationStatsModel { get; }

	public AnalyticsGlobalModel(AnalyticsProviders analyticsProviders)
	{
	}

	public void SetUserId(string uid)
	{
	}
}
