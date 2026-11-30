using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyOfferImageInfoByIndexOptionsInternal : ISettable<CopyOfferImageInfoByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_OfferId;

		private uint m_ImageInfoIndex;

		public void Set(ref CopyOfferImageInfoByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
