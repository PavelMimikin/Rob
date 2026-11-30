using System;

namespace Epic.OnlineServices.Auth
{
	internal struct CopyIdTokenOptionsInternal : ISettable<CopyIdTokenOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AccountId;

		public void Set(ref CopyIdTokenOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
