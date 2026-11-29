namespace Framework.Replication.Provider.Data;

public interface ICompositeDataProvider<out T> where T : notnull
{
	int Count { get; }

	T this[int index] { get; }

	string GetKey(int index);
}
