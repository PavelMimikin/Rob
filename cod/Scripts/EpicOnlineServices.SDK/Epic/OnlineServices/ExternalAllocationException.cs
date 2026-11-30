using System;

namespace Epic.OnlineServices
{
	internal class ExternalAllocationException : AllocationException
	{
		public ExternalAllocationException(IntPtr pointer, Type type)
			: base(null)
		{
		}
	}
}
