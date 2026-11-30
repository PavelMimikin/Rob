using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CopyItemByIdOptionsInternal : ISettable<CopyItemByIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_ItemId;

		public void Set(ref CopyItemByIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
