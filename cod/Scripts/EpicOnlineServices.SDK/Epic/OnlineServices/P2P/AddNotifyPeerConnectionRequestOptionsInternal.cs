using System;

namespace Epic.OnlineServices.P2P
{
	internal struct AddNotifyPeerConnectionRequestOptionsInternal : ISettable<AddNotifyPeerConnectionRequestOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_SocketId;

		public void Set(ref AddNotifyPeerConnectionRequestOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
