using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyModificationAddAttributeOptionsInternal : ISettable<LobbyModificationAddAttributeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Attribute;

		private LobbyAttributeVisibility m_Visibility;

		public void Set(ref LobbyModificationAddAttributeOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
