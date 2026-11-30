using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct RedeemEntitlementsOptionsInternal : ISettable<RedeemEntitlementsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_EntitlementIdCount;

		private IntPtr m_EntitlementIds;

		public void Set(ref RedeemEntitlementsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
