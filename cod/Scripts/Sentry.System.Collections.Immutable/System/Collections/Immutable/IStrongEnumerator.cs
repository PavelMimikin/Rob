using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(1)]
	internal interface IStrongEnumerator<T>
	{
		T Current { get; }

		bool MoveNext();
	}
}
