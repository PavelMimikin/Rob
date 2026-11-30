namespace ClientCore.Utils.CountAverageValue
{
	public interface ICountAverageValue
	{
		long Average { get; }

		void Add(long value);

		void Clear();
	}
}
