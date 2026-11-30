using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	[NullableContext(1)]
	internal interface IHashKeyCollection<in TKey>
	{
		IEqualityComparer<TKey> KeyComparer { get; }
	}
}
