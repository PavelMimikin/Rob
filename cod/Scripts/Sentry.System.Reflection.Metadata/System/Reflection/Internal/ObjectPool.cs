using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class ObjectPool<T> where T : class
	{
		private struct Element
		{
			internal T Value;
		}

		private readonly Element[] _items;

		private readonly Func<T> _factory;

		internal ObjectPool(Func<T> factory)
		{
		}

		internal ObjectPool(Func<T> factory, int size)
		{
		}

		private T CreateInstance()
		{
			return null;
		}

		internal T Allocate()
		{
			return null;
		}

		internal void Free(T obj)
		{
		}
	}
}
