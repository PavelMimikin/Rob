using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct UserStringHeap
	{
		internal readonly System.Reflection.Internal.MemoryBlock Block;

		public UserStringHeap(System.Reflection.Internal.MemoryBlock block)
		{
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		[NullableContext(1)]
		internal string GetString(UserStringHandle handle)
		{
			return null;
		}

		internal UserStringHandle GetNextHandle(UserStringHandle handle)
		{
			return default(UserStringHandle);
		}
	}
}
