using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyOfferByIdOptionsInternal : ISettable<CopyOfferByIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_OfferId;

		public void Set(ref CopyOfferByIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
