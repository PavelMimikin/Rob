using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct GetItemImageInfoCountOptionsInternal : ISettable<GetItemImageInfoCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_ItemId;

		public void Set(ref GetItemImageInfoCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
