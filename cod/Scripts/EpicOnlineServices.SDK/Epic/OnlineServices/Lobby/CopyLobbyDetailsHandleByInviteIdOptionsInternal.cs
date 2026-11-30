using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct CopyLobbyDetailsHandleByInviteIdOptionsInternal : ISettable<CopyLobbyDetailsHandleByInviteIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_InviteId;

		public void Set(ref CopyLobbyDetailsHandleByInviteIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
