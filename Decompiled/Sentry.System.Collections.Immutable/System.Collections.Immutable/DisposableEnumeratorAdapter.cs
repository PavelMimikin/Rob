using System.Collections.Generic;

namespace System.Collections.Immutable;

internal struct DisposableEnumeratorAdapter<T, TEnumerator> : IDisposable where TEnumerator : struct, IEnumerator<T>
{
	private readonly IEnumerator<T> _enumeratorObject = null;

	private TEnumerator _enumeratorStruct = default;

	public T Current => default;

	internal DisposableEnumeratorAdapter(TEnumerator enumerator)
	{
	}

	internal DisposableEnumeratorAdapter(IEnumerator<T> enumerator)
	{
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
		return default;
	}
}
