using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct RegisterPlayersOptionsInternal : ISettable<RegisterPlayersOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_PlayersToRegister;

		private uint m_PlayersToRegisterCount;

		public void Set(ref RegisterPlayersOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
