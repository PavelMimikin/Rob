using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	internal struct BeginSessionOptionsInternal : ISettable<BeginSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private AntiCheatClientMode m_Mode;

		public void Set(ref BeginSessionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
