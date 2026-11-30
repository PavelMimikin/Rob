using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct GuidHeap
	{
		internal readonly System.Reflection.Internal.MemoryBlock Block;

		public GuidHeap(System.Reflection.Internal.MemoryBlock block)
		{
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal Guid GetGuid(GuidHandle handle)
		{
			return default(Guid);
		}
	}
}
