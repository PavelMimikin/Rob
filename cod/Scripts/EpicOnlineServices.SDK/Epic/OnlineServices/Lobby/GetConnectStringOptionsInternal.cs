using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct GetConnectStringOptionsInternal : ISettable<GetConnectStringOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_LobbyId;

		public void Set(ref GetConnectStringOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
