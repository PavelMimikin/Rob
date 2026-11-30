using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct QueryFileListOptionsInternal : ISettable<QueryFileListOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref QueryFileListOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
