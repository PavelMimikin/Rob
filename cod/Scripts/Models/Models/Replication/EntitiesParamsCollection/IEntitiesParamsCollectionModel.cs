namespace Models.Replication.EntitiesParamsCollection
{
	public interface IEntitiesParamsCollectionModel<T>
	{
		T this[int id] { get; }

		int Count { get; }

		bool TryGet(int id, out T value);

		bool ContainsKey(int id);
	}
}
