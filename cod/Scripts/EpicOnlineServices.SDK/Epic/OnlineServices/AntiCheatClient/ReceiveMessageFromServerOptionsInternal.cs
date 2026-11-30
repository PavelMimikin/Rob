using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	internal struct ReceiveMessageFromServerOptionsInternal : ISettable<ReceiveMessageFromServerOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_DataLengthBytes;

		private IntPtr m_Data;

		public void Set(ref ReceiveMessageFromServerOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
