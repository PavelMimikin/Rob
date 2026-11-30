using System;

namespace Epic.OnlineServices.AntiCheatServer
{
	internal struct SetClientNetworkStateOptionsInternal : ISettable<SetClientNetworkStateOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ClientHandle;

		private int m_IsNetworkActive;

		public void Set(ref SetClientNetworkStateOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
