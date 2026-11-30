using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyItemImageInfoByIndexOptionsInternal : ISettable<CopyItemImageInfoByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_ItemId;

		private uint m_ImageInfoIndex;

		public void Set(ref CopyItemImageInfoByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
