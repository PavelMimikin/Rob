using System;

namespace Epic.OnlineServices.AntiCheatServer
{
	internal struct ProtectMessageOptionsInternal : ISettable<ProtectMessageOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ClientHandle;

		private uint m_DataLengthBytes;

		private IntPtr m_Data;

		private uint m_OutBufferSizeBytes;

		public void Set(ref ProtectMessageOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
