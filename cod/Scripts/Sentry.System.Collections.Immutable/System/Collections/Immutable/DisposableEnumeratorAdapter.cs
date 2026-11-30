using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	internal struct DisposableEnumeratorAdapter<T, TEnumerator> : IDisposable where TEnumerator : struct, IEnumerator<T>
	{
		private readonly IEnumerator<T> _enumeratorObject;

		private TEnumerator _enumeratorStruct;

		[Nullable(1)]
		public T Current
		{
			[NullableContext(1)]
			get
			{
				return default(T);
			}
		}

		internal DisposableEnumeratorAdapter(TEnumerator enumerator)
		{
			_enumeratorObject = null;
			_enumeratorStruct = default(TEnumerator);
		}

		[NullableContext(1)]
		internal DisposableEnumeratorAdapter(IEnumerator<T> enumerator)
		{
			_enumeratorObject = null;
			_enumeratorStruct = default(TEnumerator);
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Dispose()
		{
		}

		public DisposableEnumeratorAdapter<T, TEnumerator> GetEnumerator()
		{
			return default(DisposableEnumeratorAdapter<T, TEnumerator>);
		}
	}
}
