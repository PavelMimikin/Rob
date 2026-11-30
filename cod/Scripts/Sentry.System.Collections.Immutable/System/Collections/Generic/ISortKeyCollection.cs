using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	[NullableContext(1)]
	internal interface ISortKeyCollection<in TKey>
	{
		IComparer<TKey> KeyComparer { get; }
	}
}
