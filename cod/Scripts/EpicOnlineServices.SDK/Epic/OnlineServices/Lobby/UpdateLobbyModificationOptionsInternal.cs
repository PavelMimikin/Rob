using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct UpdateLobbyModificationOptionsInternal : ISettable<UpdateLobbyModificationOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_LobbyId;

		public void Set(ref UpdateLobbyModificationOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
