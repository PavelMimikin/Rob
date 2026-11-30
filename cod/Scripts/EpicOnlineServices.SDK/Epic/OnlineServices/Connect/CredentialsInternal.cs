using System;

namespace Epic.OnlineServices.Connect
{
	internal struct CredentialsInternal : ISettable<Credentials>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Token;

		private ExternalCredentialType m_Type;

		public void Set(ref Credentials other)
		{
		}

		public void Dispose()
		{
		}
	}
}
