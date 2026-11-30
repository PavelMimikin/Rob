using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyOfferItemByIndexOptionsInternal : ISettable<CopyOfferItemByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_OfferId;

		private uint m_ItemIndex;

		public void Set(ref CopyOfferItemByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
