using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	internal struct WindowsSteamOptionsInitOptionsInternal : ISettable<WindowsSteamOptionsInitOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_OverrideLibraryPath;

		private uint m_SteamMajorVersion;

		private uint m_SteamMinorVersion;

		private IntPtr m_SteamApiInterfaceVersionsArray;

		private uint m_SteamApiInterfaceVersionsArrayBytes;

		public void Set(ref WindowsSteamOptionsInitOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
