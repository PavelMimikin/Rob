using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyEntitlementByIdOptionsInternal : ISettable<CopyEntitlementByIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_EntitlementId;

		public void Set(ref CopyEntitlementByIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
