using System;

namespace Epic.OnlineServices.Auth
{
	internal struct TokenInternal : IGettable<Token>, ISettable<Token>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_App;

		private IntPtr m_ClientId;

		private IntPtr m_AccountId;

		private IntPtr m_AccessToken;

		private double m_ExpiresIn;

		private IntPtr m_ExpiresAt;

		private AuthTokenType m_AuthType;

		private IntPtr m_RefreshToken;

		private double m_RefreshExpiresIn;

		private IntPtr m_RefreshExpiresAt;

		public void Get(out Token other)
		{
			other = default(Token);
		}

		public void Set(ref Token other)
		{
		}

		public void Dispose()
		{
		}
	}
}
