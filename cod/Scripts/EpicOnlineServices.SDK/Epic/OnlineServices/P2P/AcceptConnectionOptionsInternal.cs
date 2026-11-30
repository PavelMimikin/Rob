using System;

namespace Epic.OnlineServices.P2P
{
	internal struct AcceptConnectionOptionsInternal : ISettable<AcceptConnectionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RemoteUserId;

		private IntPtr m_SocketId;

		public void Set(ref AcceptConnectionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
