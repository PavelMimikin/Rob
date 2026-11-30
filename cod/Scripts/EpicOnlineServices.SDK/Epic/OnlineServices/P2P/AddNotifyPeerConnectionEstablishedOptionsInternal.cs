using System;

namespace Epic.OnlineServices.P2P
{
	internal struct AddNotifyPeerConnectionEstablishedOptionsInternal : ISettable<AddNotifyPeerConnectionEstablishedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_SocketId;

		public void Set(ref AddNotifyPeerConnectionEstablishedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
