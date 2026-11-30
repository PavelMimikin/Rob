using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyModificationSetMaxMembersOptionsInternal : ISettable<LobbyModificationSetMaxMembersOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_MaxMembers;

		public void Set(ref LobbyModificationSetMaxMembersOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
