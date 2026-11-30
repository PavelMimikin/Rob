using System;
using Framework.Analytics.AnalyticsRequest;

namespace Analytics.Providers
{
	public interface IAnalyticsProvider : IDisposable
	{
		void SetUserId(string id);

		void Send(IAnalyticsRequest request);
	}
}
