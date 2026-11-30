using System;

namespace Epic.OnlineServices.Connect
{
	internal struct UserLoginInfoInternal : ISettable<UserLoginInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_DisplayName;

		private IntPtr m_NsaIdToken;

		public void Set(ref UserLoginInfo other)
		{
		}

		public void Dispose()
		{
		}
	}
}
