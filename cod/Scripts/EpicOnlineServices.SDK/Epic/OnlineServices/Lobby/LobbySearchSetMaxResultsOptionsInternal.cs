using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbySearchSetMaxResultsOptionsInternal : ISettable<LobbySearchSetMaxResultsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_MaxResults;

		public void Set(ref LobbySearchSetMaxResultsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
