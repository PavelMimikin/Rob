using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Framework.Core.MemoryOwner;

public class MemoryOwner<T> : IMemoryOwner<T>, IDisposable where T : notnull
{
	private readonly ArrayPool<T> _pool;

	private T[] _array;

	public Memory<T> Memory
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public MemoryOwner(T[] array, ArrayPool<T> pool, int length)
	{
	}

	public void Dispose()
	{
	}
}
