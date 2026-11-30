using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Collections.Generic
{
	[NullableContext(1)]
	internal interface IAsyncEnumerable<out T>
	{
		IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default(CancellationToken));
	}
}
