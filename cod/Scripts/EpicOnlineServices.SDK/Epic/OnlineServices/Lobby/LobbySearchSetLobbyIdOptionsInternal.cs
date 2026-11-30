using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbySearchSetLobbyIdOptionsInternal : ISettable<LobbySearchSetLobbyIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		public void Set(ref LobbySearchSetLobbyIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
