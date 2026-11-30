using System;

namespace Epic.OnlineServices
{
	internal class CachedArrayAllocationException : AllocationException
	{
		public CachedArrayAllocationException(IntPtr pointer, int foundLength, int expectedLength)
			: base(null)
		{
		}
	}
}
