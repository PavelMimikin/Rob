using Models.Data;
using Models.References.SecurityAlarm;

namespace Models.Models.LocationSecurityAlarms
{
	public class LocationSecurityAlarmsModel
	{
		private readonly LocationSecurityAlarmsData _data;

		public LocationSecurityAlarmsModel(LocationSecurityAlarmsData data)
		{
		}

		public void SetEndTs(LocationSecurityAlarmDescription description, long ts)
		{
		}

		public long GetEndTs(LocationSecurityAlarmDescription description)
		{
			return 0L;
		}
	}
}
