using System.Runtime.CompilerServices;

namespace Framework.Replication.Provider.Data
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface ICompositeDataProvider<out T>
	{
		int Count { get; }

		T this[int index] { get; }

		string GetKey(int index);
	}
}
