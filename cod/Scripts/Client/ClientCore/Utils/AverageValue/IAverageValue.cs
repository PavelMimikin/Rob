namespace ClientCore.Utils.AverageValue
{
	public interface IAverageValue
	{
		void Add(long value);

		bool TryGetAverage(out float average);

		bool TryGetAverage(out float average, out int count);

		float GetDeviation(float average);

		void Clear();
	}
}
