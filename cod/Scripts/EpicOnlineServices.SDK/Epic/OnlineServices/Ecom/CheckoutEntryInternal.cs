using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CheckoutEntryInternal : ISettable<CheckoutEntry>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_OfferId;

		public void Set(ref CheckoutEntry other)
		{
		}

		public void Dispose()
		{
		}
	}
}
