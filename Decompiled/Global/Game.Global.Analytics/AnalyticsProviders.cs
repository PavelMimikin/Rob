using System;
using System.Collections.Generic;
using Analytics.Providers;
using Framework.Core.Now;

namespace Game.Global.Analytics;

public class AnalyticsProviders : IDisposable
{
	private const string _jsonMediaType = "application/json";

	public IFluentAnalyticsProvider PerformanceProvider { get; }

	public IFluentAnalyticsBatchProvider PerformanceBatchProvider { get; }

	public IFluentAnalyticsBatchProvider GameBatchProvider { get; }

	public IFluentAnalyticsBatchProvider NetworkBatchProvider { get; }

	public IFluentAnalyticsProvider ClientEventsProvider { get; }

	public AnalyticsProviders(INow now, IReadOnlyList<string> fluentAddresses, string fluentToken)
	{
	}

	public void Dispose()
	{
	}
}
