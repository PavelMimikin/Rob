using System;

namespace Epic.OnlineServices.AntiCheatClient
{
	internal struct EndSessionOptionsInternal : ISettable<EndSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref EndSessionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
