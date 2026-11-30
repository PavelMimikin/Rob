using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyItemReleaseByIndexOptionsInternal : ISettable<CopyItemReleaseByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_ItemId;

		private uint m_ReleaseIndex;

		public void Set(ref CopyItemReleaseByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
