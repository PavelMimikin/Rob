using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct GetOfferItemCountOptionsInternal : ISettable<GetOfferItemCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_OfferId;

		public void Set(ref GetOfferItemCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
