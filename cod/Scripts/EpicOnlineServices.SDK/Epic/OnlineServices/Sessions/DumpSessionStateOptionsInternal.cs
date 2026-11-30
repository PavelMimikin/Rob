using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct DumpSessionStateOptionsInternal : ISettable<DumpSessionStateOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		public void Set(ref DumpSessionStateOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
