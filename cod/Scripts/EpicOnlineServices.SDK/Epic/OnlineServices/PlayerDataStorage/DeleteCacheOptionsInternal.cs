using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct DeleteCacheOptionsInternal : ISettable<DeleteCacheOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref DeleteCacheOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
