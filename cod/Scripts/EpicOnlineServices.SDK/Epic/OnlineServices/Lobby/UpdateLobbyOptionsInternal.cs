using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct UpdateLobbyOptionsInternal : ISettable<UpdateLobbyOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyModificationHandle;

		public void Set(ref UpdateLobbyOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
