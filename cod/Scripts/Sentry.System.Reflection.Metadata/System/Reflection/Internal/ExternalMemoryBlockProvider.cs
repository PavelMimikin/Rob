using System.IO;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	internal sealed class ExternalMemoryBlockProvider : System.Reflection.Internal.MemoryBlockProvider
	{
		private unsafe byte* _memory;

		private int _size;

		public override int Size
		{
			get
			{
				return 0;
			}
		}

		public unsafe byte* Pointer
		{
			get
			{
				return null;
			}
		}

		public unsafe ExternalMemoryBlockProvider(byte* memory, int size)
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

		protected override void Dispose(bool disposing)
		{
		}
	}
}
