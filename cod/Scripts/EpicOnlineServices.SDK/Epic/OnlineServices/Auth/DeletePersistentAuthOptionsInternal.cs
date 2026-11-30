using System;

namespace Epic.OnlineServices.Auth
{
	internal struct DeletePersistentAuthOptionsInternal : ISettable<DeletePersistentAuthOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_RefreshToken;

		public void Set(ref DeletePersistentAuthOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
