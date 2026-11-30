using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct CreateLobbySearchOptionsInternal : ISettable<CreateLobbySearchOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_MaxResults;

		public void Set(ref CreateLobbySearchOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
