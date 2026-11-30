using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct RegisterPlatformUserOptionsInternal : ISettable<RegisterPlatformUserOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlatformUserId;

		public void Set(ref RegisterPlatformUserOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
