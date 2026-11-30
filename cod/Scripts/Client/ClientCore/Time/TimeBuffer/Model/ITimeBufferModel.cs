namespace ClientCore.Time.TimeBuffer.Model
{
	public interface ITimeBufferModel
	{
		long TargetTime { get; }

		long Step { get; }

		long MinBufferSize { get; }

		long MaxBufferSize { get; }

		long BufferSize { get; set; }

		long RecalcTs { get; set; }

		float AverageTime { get; }

		void AddTime(int time);

		void Reset();

		bool TryGetAverageTime(out float averageTime);

		float GetDeviation(float averageTime);
	}
}
