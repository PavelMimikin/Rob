using System;

namespace Epic.OnlineServices.P2P
{
	internal struct CloseConnectionsOptionsInternal : ISettable<CloseConnectionsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_SocketId;

		public void Set(ref CloseConnectionsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
