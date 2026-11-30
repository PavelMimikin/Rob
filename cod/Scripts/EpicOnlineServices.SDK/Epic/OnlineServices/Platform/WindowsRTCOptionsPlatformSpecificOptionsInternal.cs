using System;

namespace Epic.OnlineServices.Platform
{
	internal struct WindowsRTCOptionsPlatformSpecificOptionsInternal : ISettable<WindowsRTCOptionsPlatformSpecificOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_XAudio29DllPath;

		public void Set(ref WindowsRTCOptionsPlatformSpecificOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
