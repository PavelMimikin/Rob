using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct SetGameSessionIdOptionsInternal : ISettable<SetGameSessionIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_GameSessionId;

		public void Set(ref SetGameSessionIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
