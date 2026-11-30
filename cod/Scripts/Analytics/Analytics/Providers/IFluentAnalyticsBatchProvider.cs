using System;

namespace Analytics.Providers
{
	public interface IFluentAnalyticsBatchProvider : IFluentAnalyticsProvider, IDisposable
	{
		int PendingRequestsCount { get; }

		bool HasPendingRequests { get; }

		bool HasFullBatch { get; }

		void SendBatch();
	}
}
