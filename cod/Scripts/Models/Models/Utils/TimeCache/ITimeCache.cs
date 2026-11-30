namespace Models.Utils.TimeCache
{
	public interface ITimeCache<T>
	{
		void Add(long now, T item);

		void Remove(T item);

		bool TryGetItemToRemove(long now, out T item);
	}
}
