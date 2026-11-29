using System;
using System.Buffers;

namespace Framework.Core.BufferProvider;

public class PooledBufferProvider<T> : IPooledBufferProvider<T>, IBufferProvider<T>, IDisposable where T : notnull
{
	private const int _growthFactor = 2;

	private readonly ArrayPool<T> _pool;

	private readonly int _capacity;

	private T[] _array;

	private int _length;

	public PooledBufferProvider(int capacity = 2048)
	{
	}

	public PooledBufferProvider(ArrayPool<T> pool, int capacity = 2048)
	{
	}

	public Span<T> GetSpan(int size)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public IMemoryOwner<T> Detach()
	{
		return null;
	}

	public void Dispose()
	{
	}

	private void Clear()
	{
	}

	private void Grow(int sizeHint)
	{
	}
}
