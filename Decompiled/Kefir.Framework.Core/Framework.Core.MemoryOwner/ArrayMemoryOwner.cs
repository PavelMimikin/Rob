using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Framework.Core.MemoryOwner;

public class ArrayMemoryOwner<T> : IMemoryOwner<T>, IDisposable
{
	public Memory<T> Memory
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public ArrayMemoryOwner(T[] array)
	{
	}

	public void Dispose()
	{
	}
}
