using System;

namespace Epic.OnlineServices.AntiCheatServer
{
	internal struct UnregisterClientOptionsInternal : ISettable<UnregisterClientOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ClientHandle;

		public void Set(ref UnregisterClientOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
