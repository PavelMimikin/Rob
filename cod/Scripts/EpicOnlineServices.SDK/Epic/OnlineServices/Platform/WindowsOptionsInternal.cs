using System;

namespace Epic.OnlineServices.Platform
{
	internal struct WindowsOptionsInternal : ISettable<WindowsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Reserved;

		private IntPtr m_ProductId;

		private IntPtr m_SandboxId;

		private ClientCredentialsInternal m_ClientCredentials;

		private int m_IsServer;

		private IntPtr m_EncryptionKey;

		private IntPtr m_OverrideCountryCode;

		private IntPtr m_OverrideLocaleCode;

		private IntPtr m_DeploymentId;

		private PlatformFlags m_Flags;

		private IntPtr m_CacheDirectory;

		private uint m_TickBudgetInMilliseconds;

		private IntPtr m_RTCOptions;

		private IntPtr m_IntegratedPlatformOptionsContainerHandle;

		private IntPtr m_SystemSpecificOptions;

		private IntPtr m_TaskNetworkTimeoutSeconds;

		public void Set(ref WindowsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
