using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct GetLastRedeemEntitlementsResultCountOptionsInternal : ISettable<GetLastRedeemEntitlementsResultCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private RedeemEntitlementsResultListType m_ResultType;

		public void Set(ref GetLastRedeemEntitlementsResultCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
