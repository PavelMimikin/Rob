using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct GetOfferCountOptionsInternal : ISettable<GetOfferCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref GetOfferCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
