using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	internal struct WindowsSteamOptionsInternal : ISettable<WindowsSteamOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Type;

		private IntegratedPlatformManagementFlags m_Flags;

		private IntPtr m_InitOptions;

		public void Set(ref WindowsSteamOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
