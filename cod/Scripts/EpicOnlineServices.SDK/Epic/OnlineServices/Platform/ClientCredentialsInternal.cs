using System;

namespace Epic.OnlineServices.Platform
{
	internal struct ClientCredentialsInternal : ISettable<ClientCredentials>, IDisposable
	{
		private IntPtr m_ClientId;

		private IntPtr m_ClientSecret;

		public void Set(ref ClientCredentials other)
		{
		}

		public void Dispose()
		{
		}
	}
}
