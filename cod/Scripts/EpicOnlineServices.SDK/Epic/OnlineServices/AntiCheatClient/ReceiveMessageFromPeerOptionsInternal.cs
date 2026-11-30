using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	internal struct ReceiveMessageFromPeerOptionsInternal : ISettable<ReceiveMessageFromPeerOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PeerHandle;

		private uint m_DataLengthBytes;

		private IntPtr m_Data;

		public void Set(ref ReceiveMessageFromPeerOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
