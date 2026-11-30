using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyModificationAddMemberAttributeOptionsInternal : ISettable<LobbyModificationAddMemberAttributeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Attribute;

		private LobbyAttributeVisibility m_Visibility;

		public void Set(ref LobbyModificationAddMemberAttributeOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
