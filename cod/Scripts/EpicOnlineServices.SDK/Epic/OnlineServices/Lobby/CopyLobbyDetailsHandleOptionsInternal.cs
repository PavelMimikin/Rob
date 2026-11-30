using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct CopyLobbyDetailsHandleOptionsInternal : ISettable<CopyLobbyDetailsHandleOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LocalUserId;

		public void Set(ref CopyLobbyDetailsHandleOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
