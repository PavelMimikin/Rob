using System;

namespace Epic.OnlineServices
{
	internal class CachedTypeAllocationException : AllocationException
	{
		public CachedTypeAllocationException(IntPtr pointer, Type foundType, Type expectedType)
			: base(null)
		{
		}
	}
}
