namespace Models.Timeline.Data.Internal
{
	public class TimelineSnapshotsData<T> where T : struct
	{
		public T[] Data;

		public TimelineInternalData[] InternalData;

		public int StartPointer;

		public int EndPointer;
	}
}
