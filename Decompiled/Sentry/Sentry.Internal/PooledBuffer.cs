using System;

namespace Sentry.Internal;

internal readonly struct PooledBuffer<T> : IDisposable where T : notnull
{
	public T[] Array { get; } = null;

	public PooledBuffer(int minimumLength)
	{
	}

	public void Dispose()
	{
	}
}
