using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyModificationSetAllowedPlatformIdsOptionsInternal : ISettable<LobbyModificationSetAllowedPlatformIdsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AllowedPlatformIds;

		private uint m_AllowedPlatformIdsCount;

		public void Set(ref LobbyModificationSetAllowedPlatformIdsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
