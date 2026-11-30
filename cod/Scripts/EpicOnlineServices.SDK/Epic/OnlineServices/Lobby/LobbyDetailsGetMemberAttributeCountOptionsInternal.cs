using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyDetailsGetMemberAttributeCountOptionsInternal : ISettable<LobbyDetailsGetMemberAttributeCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		public void Set(ref LobbyDetailsGetMemberAttributeCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
