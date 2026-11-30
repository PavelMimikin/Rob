using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct KickMemberOptionsInternal : ISettable<KickMemberOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref KickMemberOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
