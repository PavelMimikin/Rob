using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyLastRedeemEntitlementsResultByIndexOptionsInternal : ISettable<CopyLastRedeemEntitlementsResultByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_EntitlementIndex;

		private RedeemEntitlementsResultListType m_ResultType;

		public void Set(ref CopyLastRedeemEntitlementsResultByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
