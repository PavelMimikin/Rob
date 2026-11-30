using System.Runtime.CompilerServices;
using Framework.Analytics.AnalyticsRequest;

namespace Framework.Analytics.Analytics
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IAnalytics
	{
		void Send<T>(T request) where T : IAnalyticsRequest;
	}
}
