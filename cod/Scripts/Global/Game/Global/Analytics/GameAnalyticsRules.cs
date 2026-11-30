using Analytics.GameStart;

namespace Game.Global.Analytics
{
	public static class GameAnalyticsRules
	{
		public static void SendGameStartRequest(this AnalyticsGlobalModel analyticsGlobalModel, GameStartStep step)
		{
		}

		public static void SendFinalGameStartRequest(this AnalyticsGlobalModel analyticsGlobalModel, GameStartStep step, string battleName)
		{
		}

		public static void SendGameStartErrorRequest(this AnalyticsGlobalModel analyticsGlobalModel, GameStartStep step)
		{
		}
	}
}
