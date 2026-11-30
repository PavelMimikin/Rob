using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct HardMuteMemberOptionsInternal : ISettable<HardMuteMemberOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		private int m_HardMute;

		public void Set(ref HardMuteMemberOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
