using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionSearchSetMaxResultsOptionsInternal : ISettable<SessionSearchSetMaxResultsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_MaxSearchResults;

		public void Set(ref SessionSearchSetMaxResultsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
