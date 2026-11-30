using System.Collections.Immutable;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	internal sealed class ByteArrayMemoryProvider : System.Reflection.Internal.MemoryBlockProvider
	{
		private readonly System.Collections.Immutable.ImmutableArray<byte> _array;

		private System.Reflection.Internal.PinnedObject _pinned;

		public override int Size
		{
			get
			{
				return 0;
			}
		}

		public System.Collections.Immutable.ImmutableArray<byte> Array
		{
			get
			{
				return default(System.Collections.Immutable.ImmutableArray<byte>);
			}
		}

		internal unsafe byte* Pointer
		{
			get
			{
				return null;
			}
		}

		public ByteArrayMemoryProvider(System.Collections.Immutable.ImmutableArray<byte> array)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		[NullableContext(1)]
		protected override System.Reflection.Internal.AbstractMemoryBlock GetMemoryBlockImpl(int start, int size)
		{
			return null;
		}

		[NullableContext(1)]
		public override Stream GetStream(out System.Reflection.Internal.StreamConstraints constraints)
		{
			constraints = default(System.Reflection.Internal.StreamConstraints);
			return null;
		}
	}
}
