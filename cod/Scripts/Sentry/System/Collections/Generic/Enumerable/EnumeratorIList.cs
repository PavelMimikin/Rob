using System.Runtime.CompilerServices;

namespace System.Collections.Generic.Enumerable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal struct EnumeratorIList<T> : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly IList<T> _list;

		private int _index;

		public T Current
		{
			get
			{
				return default(T);
			}
		}

		[Nullable(2)]
		object IEnumerator.Current
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		public EnumeratorIList(IList<T> list)
		{
			_list = null;
			_index = 0;
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Dispose()
		{
		}

		public void Reset()
		{
		}
	}
}
