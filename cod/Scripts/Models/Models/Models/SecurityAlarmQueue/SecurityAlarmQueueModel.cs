using Models.Models.SecurityAlarm;
using Models.Utils.LinkedQueue;

namespace Models.Models.SecurityAlarmQueue
{
	public class SecurityAlarmQueueModel
	{
		private readonly ILinkedQueue<SecurityAlarmModel> _queue;

		public bool IsEmpty()
		{
			return false;
		}

		public SecurityAlarmModel ClosestEnd()
		{
			return null;
		}

		public void Add(SecurityAlarmModel model)
		{
		}

		public void Remove(SecurityAlarmModel model)
		{
		}
	}
}
