using System.Collections.Immutable;
using System.Reflection.Internal;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[IsReadOnly]
	internal struct PEMemoryBlock
	{
		private readonly System.Reflection.Internal.AbstractMemoryBlock _block;

		private readonly int _offset;

		public unsafe byte* Pointer
		{
			get
			{
				return null;
			}
		}

		public int Length
		{
			get
			{
				return 0;
			}
		}

		[NullableContext(1)]
		internal PEMemoryBlock(System.Reflection.Internal.AbstractMemoryBlock block, int offset = 0)
		{
			_block = null;
			_offset = 0;
		}

		public System.Reflection.Metadata.BlobReader GetReader()
		{
			return default(System.Reflection.Metadata.BlobReader);
		}

		public System.Reflection.Metadata.BlobReader GetReader(int start, int length)
		{
			return default(System.Reflection.Metadata.BlobReader);
		}

		public System.Collections.Immutable.ImmutableArray<byte> GetContent()
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}

		public System.Collections.Immutable.ImmutableArray<byte> GetContent(int start, int length)
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}
	}
}
