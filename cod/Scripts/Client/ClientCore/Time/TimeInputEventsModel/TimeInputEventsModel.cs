using Models.Utils.Collections.EventsSet;

namespace ClientCore.Time.TimeInputEventsModel
{
	public class TimeInputEventsModel : ITimeInputEventsModel
	{
		private readonly IEventsSet<TimeInputData> _eventsSet;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public ref TimeInputData GetEvent(int index)
		{
			throw null;
		}

		public void Add(long inputIndex, int inputBufferTime)
		{
		}

		public void Clear()
		{
		}
	}
}
