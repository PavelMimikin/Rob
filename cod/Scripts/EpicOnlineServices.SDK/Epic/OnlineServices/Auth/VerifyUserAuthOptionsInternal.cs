using System;

namespace Epic.OnlineServices.Auth
{
	internal struct VerifyUserAuthOptionsInternal : ISettable<VerifyUserAuthOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AuthToken;

		public void Set(ref VerifyUserAuthOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
