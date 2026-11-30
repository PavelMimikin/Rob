using System;

namespace Epic.OnlineServices.AntiCheatServer
{
	internal struct ReceiveMessageFromClientOptionsInternal : ISettable<ReceiveMessageFromClientOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ClientHandle;

		private uint m_DataLengthBytes;

		private IntPtr m_Data;

		public void Set(ref ReceiveMessageFromClientOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
