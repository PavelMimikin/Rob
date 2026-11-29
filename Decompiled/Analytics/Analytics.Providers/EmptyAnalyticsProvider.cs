using System;
using Framework.Analytics.AnalyticsRequest;

namespace Analytics.Providers;

public class EmptyAnalyticsProvider : IAnalyticsProvider, IDisposable, IFluentAnalyticsBatchProvider, IFluentAnalyticsProvider
{
	public int PendingRequestsCount => 0;

	public bool HasPendingRequests => false;

	public bool HasFullBatch => false;

	public void SetUserId(string id)
	{
	}

	public void Send(IAnalyticsRequest request)
	{
	}

	public void Send(AnalyticsRequest request)
	{
	}

	public void SendBatch()
	{
	}

	public void Dispose()
	{
	}
}
