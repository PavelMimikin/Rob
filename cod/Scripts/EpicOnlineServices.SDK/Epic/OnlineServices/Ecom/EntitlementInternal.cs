using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct EntitlementInternal : IGettable<Entitlement>
	{
		private int m_ApiVersion;

		private IntPtr m_EntitlementName;

		private IntPtr m_EntitlementId;

		private IntPtr m_CatalogItemId;

		private int m_ServerIndex;

		private int m_Redeemed;

		private long m_EndTimestamp;

		public void Get(out Entitlement other)
		{
			other = default(Entitlement);
		}
	}
}
