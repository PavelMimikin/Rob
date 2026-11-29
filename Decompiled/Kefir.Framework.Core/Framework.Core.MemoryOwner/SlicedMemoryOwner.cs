using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Framework.Core.MemoryOwner;

public class SlicedMemoryOwner<T> : IMemoryOwner<T>, IDisposable where T : notnull
{
	private IMemoryOwner<T>? _owner;

	public Memory<T> Memory
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public SlicedMemoryOwner(IMemoryOwner<T> owner, int start)
	{
	}

	public SlicedMemoryOwner(IMemoryOwner<T> owner, int start, int length)
	{
	}

	private SlicedMemoryOwner(IMemoryOwner<T> owner, Memory<T> memory)
	{
	}

	public void Dispose()
	{
	}
}
