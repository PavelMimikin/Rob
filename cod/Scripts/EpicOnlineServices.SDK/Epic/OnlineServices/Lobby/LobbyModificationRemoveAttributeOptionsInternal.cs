using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyModificationRemoveAttributeOptionsInternal : ISettable<LobbyModificationRemoveAttributeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		public void Set(ref LobbyModificationRemoveAttributeOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
