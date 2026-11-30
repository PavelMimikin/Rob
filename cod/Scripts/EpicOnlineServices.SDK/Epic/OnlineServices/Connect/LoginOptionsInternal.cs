using System;

namespace Epic.OnlineServices.Connect
{
	internal struct LoginOptionsInternal : ISettable<LoginOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Credentials;

		private IntPtr m_UserLoginInfo;

		public void Set(ref LoginOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
