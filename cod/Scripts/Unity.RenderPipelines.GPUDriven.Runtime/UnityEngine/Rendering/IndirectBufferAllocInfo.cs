using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
	internal struct IndirectBufferAllocInfo
	{
		public int drawAllocIndex;

		public int drawCount;

		public int instanceAllocIndex;

		public int instanceCount;

		public bool IsEmpty()
		{
			return false;
		}

		public bool IsWithinLimits([In][IsReadOnly] ref IndirectBufferLimits limits)
		{
			return false;
		}

		public int GetExtraDrawInfoSlotIndex()
		{
			return 0;
		}
	}
}
