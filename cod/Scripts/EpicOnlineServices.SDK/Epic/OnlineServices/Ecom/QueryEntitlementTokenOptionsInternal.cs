using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct QueryEntitlementTokenOptionsInternal : ISettable<QueryEntitlementTokenOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_EntitlementNames;

		private uint m_EntitlementNameCount;

		public void Set(ref QueryEntitlementTokenOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
