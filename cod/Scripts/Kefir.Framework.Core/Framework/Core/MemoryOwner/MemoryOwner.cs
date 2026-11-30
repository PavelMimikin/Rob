using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Framework.Core.MemoryOwner
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class MemoryOwner<T> : IMemoryOwner<T>, IDisposable
	{
		private readonly ArrayPool<T> _pool;

		private T[] _array;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		public Memory<T> Memory
		{
			get; [param: System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
			private set;
		}

		public MemoryOwner(T[] array, ArrayPool<T> pool, int length)
		{
		}

		public void Dispose()
		{
		}
	}
}
