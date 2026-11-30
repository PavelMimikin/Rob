using Models.Models.LocationSecurityAlarms;
using Models.Models.SecurityAlarm;
using Models.Utils.LinkedQueue;

namespace Models.Models.SecurityAlarmLocationQueueModel
{
	public class SecurityAlarmQueueLocationModel
	{
		private readonly long _alarmDuration;

		private readonly LocationSecurityAlarmsModel _locationSecurityAlarmsModel;

		private readonly ILinkedQueue<SecurityAlarmModel> _queue;

		public SecurityAlarmQueueLocationModel(long alarmDuration, LocationSecurityAlarmsModel locationSecurityAlarmsModel)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}

		public SecurityAlarmModel ClosestEnd()
		{
			return null;
		}

		public void StartAlarm(SecurityAlarmModel model, long now)
		{
		}

		public void ResetAlarm(SecurityAlarmModel model)
		{
		}

		private void SetEndTs(long endTs, SecurityAlarmModel model)
		{
		}
	}
}
