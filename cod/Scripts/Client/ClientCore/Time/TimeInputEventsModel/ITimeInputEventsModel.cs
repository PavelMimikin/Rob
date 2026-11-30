namespace ClientCore.Time.TimeInputEventsModel
{
	public interface ITimeInputEventsModel
	{
		int Count { get; }

		ref TimeInputData GetEvent(int index);

		void Add(long inputIndex, int inputBufferTime);

		void Clear();
	}
}
