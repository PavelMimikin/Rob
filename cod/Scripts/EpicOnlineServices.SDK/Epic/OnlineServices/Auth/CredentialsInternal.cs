using System;

namespace Epic.OnlineServices.Auth
{
	internal struct CredentialsInternal : ISettable<Credentials>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Id;

		private IntPtr m_Token;

		private LoginCredentialType m_Type;

		private IntPtr m_SystemAuthCredentialsOptions;

		private ExternalCredentialType m_ExternalType;

		public void Set(ref Credentials other)
		{
		}

		public void Dispose()
		{
		}
	}
}
