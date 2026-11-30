using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Framework.Core.MemoryOwner
{
	public class ArrayMemoryOwner<T> : IMemoryOwner<T>, IDisposable
	{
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

		[System.Runtime.CompilerServices.NullableContext(1)]
		public ArrayMemoryOwner(T[] array)
		{
		}

		public void Dispose()
		{
		}
	}
}
