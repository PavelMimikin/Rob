namespace ClientCore.Time.TimeUpdateEventsModel
{
	public interface ITimeUpdateEventsModel
	{
		int Count { get; }

		ref TimeUpdateData GetEvent(int index);

		void Add(long serverRealTs, long tickIndex, long clientReceiveTs);

		void Clear();
	}
}
