using System;

namespace Epic.OnlineServices.Connect
{
	internal struct CopyIdTokenOptionsInternal : ISettable<CopyIdTokenOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref CopyIdTokenOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
