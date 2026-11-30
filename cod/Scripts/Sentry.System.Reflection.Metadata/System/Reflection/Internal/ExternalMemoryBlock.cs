using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	internal sealed class ExternalMemoryBlock : System.Reflection.Internal.AbstractMemoryBlock
	{
		private readonly object _memoryOwner;

		private unsafe byte* _buffer;

		private int _size;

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

		public unsafe ExternalMemoryBlock([Nullable(1)] object memoryOwner, byte* buffer, int size)
		{
		}

		public override void Dispose()
		{
		}
	}
}
