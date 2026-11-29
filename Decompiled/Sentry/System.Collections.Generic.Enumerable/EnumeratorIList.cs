namespace System.Collections.Generic.Enumerable;

internal struct EnumeratorIList<T>(IList<T> list) : IEnumerator<T>, IEnumerator, IDisposable where T : notnull
{
	private readonly IList<T> _list = null;

	private int _index = 0;

	public T Current => default;

	object? IEnumerator.Current => null;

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
