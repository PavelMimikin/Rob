using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct WriteFileOptionsInternal : ISettable<WriteFileOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		private uint m_ChunkLengthBytes;

		private IntPtr m_WriteFileDataCallback;

		private IntPtr m_FileTransferProgressCallback;

		public void Set(ref WriteFileOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
