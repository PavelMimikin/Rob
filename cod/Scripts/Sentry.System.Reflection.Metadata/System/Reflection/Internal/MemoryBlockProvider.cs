using System.IO;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class MemoryBlockProvider : IDisposable
	{
		public abstract int Size { get; }

		public System.Reflection.Internal.AbstractMemoryBlock GetMemoryBlock()
		{
			return null;
		}

		public System.Reflection.Internal.AbstractMemoryBlock GetMemoryBlock(int start, int size)
		{
			return null;
		}

		protected abstract System.Reflection.Internal.AbstractMemoryBlock GetMemoryBlockImpl(int start, int size);

		public abstract Stream GetStream(out System.Reflection.Internal.StreamConstraints constraints);

		protected abstract void Dispose(bool disposing);

		public void Dispose()
		{
		}
	}
}
