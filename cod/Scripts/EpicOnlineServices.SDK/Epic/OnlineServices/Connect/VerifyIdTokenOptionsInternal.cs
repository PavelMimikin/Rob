using System;

namespace Epic.OnlineServices.Connect
{
	internal struct VerifyIdTokenOptionsInternal : ISettable<VerifyIdTokenOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_IdToken;

		public void Set(ref VerifyIdTokenOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
