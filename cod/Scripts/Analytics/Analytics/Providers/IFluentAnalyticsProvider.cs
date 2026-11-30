using System;

namespace Analytics.Providers
{
	public interface IFluentAnalyticsProvider : IDisposable
	{
		void SetUserId(string id);

		void Send(AnalyticsRequest request);
	}
}
