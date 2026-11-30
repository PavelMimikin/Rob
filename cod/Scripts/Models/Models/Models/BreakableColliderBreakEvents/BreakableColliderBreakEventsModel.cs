using Models.Utils.Collections.EventsSet;

namespace Models.Models.BreakableColliderBreakEvents
{
	public class BreakableColliderBreakEventsModel
	{
		private readonly IEventsSet<BreakableColliderBreakEventData> _eventsSet;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public ref BreakableColliderBreakEventData GetEvent(int index)
		{
			throw null;
		}

		public void Add(int breakInitiatorEntityId, int breakableColliderIndex)
		{
		}

		public void Clear()
		{
		}
	}
}
