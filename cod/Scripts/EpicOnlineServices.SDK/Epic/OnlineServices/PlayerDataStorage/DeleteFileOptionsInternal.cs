using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct DeleteFileOptionsInternal : ISettable<DeleteFileOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		public void Set(ref DeleteFileOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
