using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(2)]
	internal interface IImmutableArray
	{
		Array Array { get; }
	}
}
