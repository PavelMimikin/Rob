using Models.Utils.Collections.EventsSet;

namespace ClientCore.Time.TimeUpdateEventsModel
{
	public class TimeUpdateEventsModel : ITimeUpdateEventsModel
	{
		private readonly IEventsSet<TimeUpdateData> _eventsSet;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public ref TimeUpdateData GetEvent(int index)
		{
			throw null;
		}

		public void Add(long serverRealTs, long tickIndex, long clientReceiveTs)
		{
		}

		public void Clear()
		{
		}
	}
}
