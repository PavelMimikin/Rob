using Analytics.Providers;

namespace Network.Analytics
{
	public static class NetworkUdpAnalyticsRules
	{
		public static void SendUdpRequest(this IFluentAnalyticsBatchProvider analyticsBatchProvider, string sessionId, string host, bool isProxy, string connectionId)
		{
		}

		public static void SendUdpErrorRequest(this IFluentAnalyticsBatchProvider analyticsBatchProvider, string sessionId, string host, bool isProxy, string connectionId, string error)
		{
		}
	}
}
