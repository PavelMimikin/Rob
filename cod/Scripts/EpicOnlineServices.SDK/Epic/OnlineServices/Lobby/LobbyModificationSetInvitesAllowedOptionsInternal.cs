using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyModificationSetInvitesAllowedOptionsInternal : ISettable<LobbyModificationSetInvitesAllowedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private int m_InvitesAllowed;

		public void Set(ref LobbyModificationSetInvitesAllowedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
