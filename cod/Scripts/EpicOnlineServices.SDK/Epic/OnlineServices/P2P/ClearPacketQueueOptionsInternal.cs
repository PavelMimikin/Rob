using System;

namespace Epic.OnlineServices.P2P
{
	internal struct ClearPacketQueueOptionsInternal : ISettable<ClearPacketQueueOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RemoteUserId;

		private IntPtr m_SocketId;

		public void Set(ref ClearPacketQueueOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
