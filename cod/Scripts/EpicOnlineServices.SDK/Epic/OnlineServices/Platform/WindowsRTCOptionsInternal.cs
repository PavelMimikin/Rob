using System;

namespace Epic.OnlineServices.Platform
{
	internal struct WindowsRTCOptionsInternal : ISettable<WindowsRTCOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlatformSpecificOptions;

		private RTCBackgroundMode m_BackgroundMode;

		private IntPtr m_Reserved;

		public void Set(ref WindowsRTCOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
