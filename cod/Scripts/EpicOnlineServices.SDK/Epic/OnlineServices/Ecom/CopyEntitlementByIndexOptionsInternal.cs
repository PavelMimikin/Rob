using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyEntitlementByIndexOptionsInternal : ISettable<CopyEntitlementByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_EntitlementIndex;

		public void Set(ref CopyEntitlementByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
