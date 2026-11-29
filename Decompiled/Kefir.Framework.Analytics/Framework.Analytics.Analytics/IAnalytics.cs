using Framework.Analytics.AnalyticsRequest;

namespace Framework.Analytics.Analytics;

public interface IAnalytics
{
	void Send<T>(T request) where T : notnull, IAnalyticsRequest;
}
