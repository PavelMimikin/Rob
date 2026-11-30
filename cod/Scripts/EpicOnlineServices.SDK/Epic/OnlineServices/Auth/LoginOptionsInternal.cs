using System;

namespace Epic.OnlineServices.Auth
{
	internal struct LoginOptionsInternal : ISettable<LoginOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Credentials;

		private AuthScopeFlags m_ScopeFlags;

		private LoginFlags m_LoginFlags;

		public void Set(ref LoginOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
