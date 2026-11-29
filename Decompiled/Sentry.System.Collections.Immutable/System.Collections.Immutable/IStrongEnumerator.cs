namespace System.Collections.Immutable;

internal interface IStrongEnumerator<T> where T : notnull
{
	T Current { get; }

	bool MoveNext();
}
