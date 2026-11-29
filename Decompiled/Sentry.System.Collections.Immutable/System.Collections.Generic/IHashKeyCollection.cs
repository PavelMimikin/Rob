namespace System.Collections.Generic;

internal interface IHashKeyCollection<in TKey> where TKey : notnull
{
	IEqualityComparer<TKey> KeyComparer { get; }
}
