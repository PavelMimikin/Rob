namespace Models.Utils.Collections.EventsSet
{
	public class EventsSet<T> : IEventsSet<T> where T : struct
	{
		private T[] _data;

		private int _count;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public EventsSet(int capacity = 8)
		{
		}

		public ref T GetEvent(int index)
		{
			throw null;
		}

		public int Add()
		{
			return 0;
		}

		public void Clear()
		{
		}
	}
}
