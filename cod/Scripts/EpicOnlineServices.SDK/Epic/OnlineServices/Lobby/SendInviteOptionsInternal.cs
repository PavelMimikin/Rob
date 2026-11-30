using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct SendInviteOptionsInternal : ISettable<SendInviteOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref SendInviteOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
