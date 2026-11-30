namespace Models.Utils.Collections.RandomSet
{
	public interface IRandomSetCollection<T>
	{
		int Count { get; }

		void Add(T item);

		void Remove(T item);

		T GetRandom();
	}
}
