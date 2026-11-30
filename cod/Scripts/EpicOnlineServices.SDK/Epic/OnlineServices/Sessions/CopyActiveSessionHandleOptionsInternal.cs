using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct CopyActiveSessionHandleOptionsInternal : ISettable<CopyActiveSessionHandleOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		public void Set(ref CopyActiveSessionHandleOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
