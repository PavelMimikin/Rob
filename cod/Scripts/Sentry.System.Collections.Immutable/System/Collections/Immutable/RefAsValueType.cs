using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	[Nullable(0)]
	[DebuggerDisplay("{Value,nq}")]
	internal struct RefAsValueType<T>
	{
		internal T Value;

		internal RefAsValueType(T value)
		{
			Value = default(T);
		}
	}
}
