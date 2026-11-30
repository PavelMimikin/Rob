using Analytics.ClientEvents;
using Game.Global.UI.SkinCenter;

namespace Game.Global.Analytics.ClientEvents
{
	public static class SendClientEventsAnalyticsRules
	{
		public static void SendOpenFrom(GlobalModel globalModel, ClientEventTag screen, string openedFrom)
		{
		}

		public static void SendOpen(GlobalModel globalModel, ClientEventTag screen, ClientEventLabel eventLabel = ClientEventLabel.None, string label2 = null)
		{
		}

		public static void SendOpen(GlobalModel globalModel, SkinCenterTab.Navigation navigationTab)
		{
		}

		public static void SendOpen(GlobalModel globalModel, ClientEventTag screen, string label1 = null, string label2 = null)
		{
		}

		public static void SendOpenWithAntispam(GlobalModel globalModel, ClientEventTag screen, ClientEventLabel eventLabel)
		{
		}
	}
}
