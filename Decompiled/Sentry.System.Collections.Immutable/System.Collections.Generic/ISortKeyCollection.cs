namespace System.Collections.Generic;

internal interface ISortKeyCollection<in TKey> where TKey : notnull
{
	IComparer<TKey> KeyComparer { get; }
}
