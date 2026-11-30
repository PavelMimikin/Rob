using System;

namespace Epic.OnlineServices.UI
{
	internal struct PrePresentOptionsInternal : ISettable<PrePresentOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlatformSpecificData;

		public void Set(ref PrePresentOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
