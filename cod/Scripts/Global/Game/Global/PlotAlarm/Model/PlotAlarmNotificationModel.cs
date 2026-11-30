using System.Collections.Generic;

namespace Game.Global.PlotAlarm.Model
{
	public class PlotAlarmNotificationModel
	{
		private const long _showingDelay = 1000L;

		private readonly Dictionary<long, PlotAlarmNotification> _notificationsQueue;

		public void TryEnqueue(PlotAlarmNotification notification)
		{
		}

		public bool TryPeek(long now, out PlotAlarmNotification notification)
		{
			notification = null;
			return false;
		}

		public bool TryDequeue(long now, out PlotAlarmNotification notification)
		{
			notification = null;
			return false;
		}
	}
}
