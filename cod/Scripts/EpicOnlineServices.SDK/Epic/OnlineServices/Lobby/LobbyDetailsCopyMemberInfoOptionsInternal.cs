using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyDetailsCopyMemberInfoOptionsInternal : ISettable<LobbyDetailsCopyMemberInfoOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		public void Set(ref LobbyDetailsCopyMemberInfoOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
