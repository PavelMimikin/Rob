using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CheckoutOptionsInternal : ISettable<CheckoutOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_OverrideCatalogNamespace;

		private uint m_EntryCount;

		private IntPtr m_Entries;

		private CheckoutOrientation m_PreferredOrientation;

		public void Set(ref CheckoutOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
