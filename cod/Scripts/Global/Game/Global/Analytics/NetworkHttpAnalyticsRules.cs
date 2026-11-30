using ClientCore.Http;
using Game.Start;

namespace Game.Global.Analytics
{
	public static class NetworkHttpAnalyticsRules
	{
		public static void SendHttpRequest(this AnalyticsGlobalModel analyticsGlobalModel, string url, string connectionId)
		{
		}

		public static void SendHttpErrorRequest(this AnalyticsGlobalModel analyticsGlobalModel, StartGameError startGameError, string connectionId)
		{
		}

		public static void SendHttpErrorRequest(this AnalyticsGlobalModel analyticsGlobalModel, HttpFail fail, string connectionId)
		{
		}
	}
}
