using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbySearchFindOptionsInternal : ISettable<LobbySearchFindOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref LobbySearchFindOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
