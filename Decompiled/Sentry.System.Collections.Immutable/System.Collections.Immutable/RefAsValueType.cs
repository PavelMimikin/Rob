using System.Diagnostics;

namespace System.Collections.Immutable;

[DebuggerDisplay("{Value,nq}")]
internal struct RefAsValueType<T> where T : notnull
{
	internal T Value = default;

	internal RefAsValueType(T value)
	{
	}
}
