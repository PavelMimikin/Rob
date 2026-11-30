using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionModificationSetMaxPlayersOptionsInternal : ISettable<SessionModificationSetMaxPlayersOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_MaxPlayers;

		public void Set(ref SessionModificationSetMaxPlayersOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
