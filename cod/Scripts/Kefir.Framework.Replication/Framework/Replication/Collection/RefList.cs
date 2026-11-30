using System.Runtime.CompilerServices;

namespace Framework.Replication.Collection
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public sealed class RefList<T>
	{
		private const int _minCapacity = 4;

		private T[] _items;

		private int _count;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public ref T this[int index]
		{
			get
			{
				throw null;
			}
		}

		public int Add()
		{
			return 0;
		}

		public void Clear()
		{
		}
	}
}
