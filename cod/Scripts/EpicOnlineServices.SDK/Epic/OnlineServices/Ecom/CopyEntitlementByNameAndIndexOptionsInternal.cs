using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyEntitlementByNameAndIndexOptionsInternal : ISettable<CopyEntitlementByNameAndIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_EntitlementName;

		private uint m_Index;

		public void Set(ref CopyEntitlementByNameAndIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
