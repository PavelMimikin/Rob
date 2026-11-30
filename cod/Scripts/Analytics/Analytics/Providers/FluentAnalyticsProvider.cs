using System;
using Framework.Core.Now;
using Framework.Utility.Sink;

namespace Analytics.Providers
{
	public class FluentAnalyticsProvider : IFluentAnalyticsProvider, IDisposable
	{
		private readonly ISink _sink;

		private readonly INow _now;

		private readonly string _platform;

		private readonly string _version;

		private string _uid;

		public FluentAnalyticsProvider(ISink sink, INow now)
		{
		}

		public void SetUserId(string id)
		{
		}

		public void Send(AnalyticsRequest request)
		{
		}

		public void Dispose()
		{
		}
	}
}
