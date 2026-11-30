using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	internal sealed class ByteArrayMemoryBlock : System.Reflection.Internal.AbstractMemoryBlock
	{
		private System.Reflection.Internal.ByteArrayMemoryProvider _provider;

		private readonly int _start;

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
		internal ByteArrayMemoryBlock(System.Reflection.Internal.ByteArrayMemoryProvider provider, int start, int size)
		{
		}

		public override void Dispose()
		{
		}

		public override System.Collections.Immutable.ImmutableArray<byte> GetContentUnchecked(int start, int length)
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}
	}
}
