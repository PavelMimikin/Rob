using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection.Internal
{
	internal sealed class MemoryMappedFileBlock : System.Reflection.Internal.AbstractMemoryBlock
	{
		private sealed class DisposableData : System.Reflection.Internal.CriticalDisposableObject
		{
			private IDisposable _accessor;

			private SafeBuffer _safeBuffer;

			private unsafe byte* _pointer;

			public unsafe byte* Pointer
			{
				get
				{
					return null;
				}
			}

			public DisposableData(IDisposable accessor, SafeBuffer safeBuffer, long offset)
			{
			}

			protected override void Release()
			{
			}
		}

		private readonly DisposableData _data;

		private readonly int _size;

		public unsafe override byte* Pointer
		{
			get
			{
				return null;
			}
		}

		public override int Size
		{
			get
			{
				return 0;
			}
		}

		[NullableContext(1)]
		internal MemoryMappedFileBlock(IDisposable accessor, SafeBuffer safeBuffer, long offset, int size)
		{
		}

		public override void Dispose()
		{
		}
	}
}
