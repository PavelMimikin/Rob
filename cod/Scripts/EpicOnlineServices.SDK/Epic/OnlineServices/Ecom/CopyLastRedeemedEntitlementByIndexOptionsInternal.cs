using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyLastRedeemedEntitlementByIndexOptionsInternal : ISettable<CopyLastRedeemedEntitlementByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_RedeemedEntitlementIndex;

		public void Set(ref CopyLastRedeemedEntitlementByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
