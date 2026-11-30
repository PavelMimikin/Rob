using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbySearchSetTargetUserIdOptionsInternal : ISettable<LobbySearchSetTargetUserIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		public void Set(ref LobbySearchSetTargetUserIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
