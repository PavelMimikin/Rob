using System;

namespace Epic.OnlineServices.P2P
{
	internal struct SocketIdInternal : IGettable<SocketId>, ISettable<SocketId>, IDisposable
	{
		private int m_ApiVersion;

		private byte[] m_SocketName;

		public void Get(out SocketId other)
		{
			other = default(SocketId);
		}

		public void Set(ref SocketId other)
		{
		}

		public void Dispose()
		{
		}
	}
}
