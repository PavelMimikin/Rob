using System;

namespace Epic.OnlineServices.Platform
{
	internal struct RTCOptionsInternal : ISettable<RTCOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlatformSpecificOptions;

		private RTCBackgroundMode m_BackgroundMode;

		private IntPtr m_Reserved;

		public void Set(ref RTCOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
