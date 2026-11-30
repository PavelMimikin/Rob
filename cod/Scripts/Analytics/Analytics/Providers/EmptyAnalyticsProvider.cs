using System;
using Framework.Analytics.AnalyticsRequest;

namespace Analytics.Providers
{
	public class EmptyAnalyticsProvider : IAnalyticsProvider, IDisposable, IFluentAnalyticsBatchProvider, IFluentAnalyticsProvider
	{
		public int PendingRequestsCount
		{
			get
			{
				return 0;
			}
		}

		public bool HasPendingRequests
		{
			get
			{
				return false;
			}
		}

		public bool HasFullBatch
		{
			get
			{
				return false;
			}
		}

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
}
