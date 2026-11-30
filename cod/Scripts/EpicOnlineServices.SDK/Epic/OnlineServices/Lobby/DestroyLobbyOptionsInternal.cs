using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct DestroyLobbyOptionsInternal : ISettable<DestroyLobbyOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_LobbyId;

		public void Set(ref DestroyLobbyOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
