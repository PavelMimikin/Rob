using System;

namespace Epic.OnlineServices.Auth
{
	internal struct LogoutOptionsInternal : ISettable<LogoutOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref LogoutOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
