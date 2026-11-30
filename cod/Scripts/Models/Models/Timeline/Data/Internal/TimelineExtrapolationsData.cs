namespace Models.Timeline.Data.Internal
{
	public class TimelineExtrapolationsData<T> where T : struct
	{
		public int TicksCount;

		public TimelineExtrapolationTickData[] Ticks;

		public int DataCount;

		public T[] Data;

		public TimelineInternalData[] InternalData;
	}
}
