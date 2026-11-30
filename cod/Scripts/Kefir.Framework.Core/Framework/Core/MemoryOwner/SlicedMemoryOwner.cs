using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Framework.Core.MemoryOwner
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class SlicedMemoryOwner<T> : IMemoryOwner<T>, IDisposable
	{
		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		private IMemoryOwner<T> _owner;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		[CompilerGenerated]
		private readonly Memory<T> _003CMemory_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		public Memory<T> Memory
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CMemory_003Ek__BackingField;
			}
		}

		public SlicedMemoryOwner(IMemoryOwner<T> owner, int start)
		{
		}

		public SlicedMemoryOwner(IMemoryOwner<T> owner, int start, int length)
		{
		}

		private SlicedMemoryOwner(IMemoryOwner<T> owner, [System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })] Memory<T> memory)
		{
		}

		public void Dispose()
		{
		}
	}
}
