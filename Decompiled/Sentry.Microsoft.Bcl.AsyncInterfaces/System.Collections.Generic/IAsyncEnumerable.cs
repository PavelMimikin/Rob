using System.Threading;

namespace System.Collections.Generic;

internal interface IAsyncEnumerable<out T> where T : notnull
{
	IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default(CancellationToken));
}
