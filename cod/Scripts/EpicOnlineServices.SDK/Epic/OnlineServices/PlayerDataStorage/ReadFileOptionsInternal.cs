using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct ReadFileOptionsInternal : ISettable<ReadFileOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		private uint m_ReadChunkLengthBytes;

		private IntPtr m_ReadFileDataCallback;

		private IntPtr m_FileTransferProgressCallback;

		public void Set(ref ReadFileOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
