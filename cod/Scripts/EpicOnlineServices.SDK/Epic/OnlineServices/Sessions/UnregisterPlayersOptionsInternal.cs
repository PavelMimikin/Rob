using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct UnregisterPlayersOptionsInternal : ISettable<UnregisterPlayersOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_PlayersToUnregister;

		private uint m_PlayersToUnregisterCount;

		public void Set(ref UnregisterPlayersOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
