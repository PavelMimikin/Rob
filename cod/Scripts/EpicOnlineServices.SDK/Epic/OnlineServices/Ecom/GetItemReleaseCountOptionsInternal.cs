using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct GetItemReleaseCountOptionsInternal : ISettable<GetItemReleaseCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_ItemId;

		public void Set(ref GetItemReleaseCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
