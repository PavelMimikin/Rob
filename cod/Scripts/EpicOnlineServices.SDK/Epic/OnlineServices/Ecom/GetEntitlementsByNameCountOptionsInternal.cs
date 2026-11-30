using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct GetEntitlementsByNameCountOptionsInternal : ISettable<GetEntitlementsByNameCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_EntitlementName;

		public void Set(ref GetEntitlementsByNameCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
