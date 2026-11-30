using System;

namespace Epic.OnlineServices.P2P
{
	internal struct AddNotifyPeerConnectionClosedOptionsInternal : ISettable<AddNotifyPeerConnectionClosedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_SocketId;

		public void Set(ref AddNotifyPeerConnectionClosedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
