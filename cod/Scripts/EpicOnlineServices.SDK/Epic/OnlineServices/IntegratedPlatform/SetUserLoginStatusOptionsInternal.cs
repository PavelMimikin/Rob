using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	internal struct SetUserLoginStatusOptionsInternal : ISettable<SetUserLoginStatusOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlatformType;

		private IntPtr m_LocalPlatformUserId;

		private LoginStatus m_CurrentLoginStatus;

		public void Set(ref SetUserLoginStatusOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
