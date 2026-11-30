namespace Models.Utils.Collections.EventsSet
{
	public interface IEventsSet<T> where T : struct
	{
		int Count { get; }

		ref T GetEvent(int index);

		int Add();

		void Clear();
	}
}
