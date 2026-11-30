using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct QueryOffersOptionsInternal : ISettable<QueryOffersOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_OverrideCatalogNamespace;

		public void Set(ref QueryOffersOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
