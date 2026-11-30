using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct QueryEntitlementsOptionsInternal : ISettable<QueryEntitlementsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_EntitlementNames;

		private uint m_EntitlementNameCount;

		private int m_IncludeRedeemed;

		private IntPtr m_OverrideCatalogNamespace;

		public void Set(ref QueryEntitlementsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
