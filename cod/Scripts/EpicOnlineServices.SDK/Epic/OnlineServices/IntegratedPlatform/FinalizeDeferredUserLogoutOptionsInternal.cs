using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	internal struct FinalizeDeferredUserLogoutOptionsInternal : ISettable<FinalizeDeferredUserLogoutOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlatformType;

		private IntPtr m_LocalPlatformUserId;

		private LoginStatus m_ExpectedLoginStatus;

		public void Set(ref FinalizeDeferredUserLogoutOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
