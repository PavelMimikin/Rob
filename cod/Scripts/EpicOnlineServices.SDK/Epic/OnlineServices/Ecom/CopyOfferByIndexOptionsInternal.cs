using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyOfferByIndexOptionsInternal : ISettable<CopyOfferByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_OfferIndex;

		public void Set(ref CopyOfferByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
