using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct UnregisterPlatformUserOptionsInternal : ISettable<UnregisterPlatformUserOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlatformUserId;

		public void Set(ref UnregisterPlatformUserOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
