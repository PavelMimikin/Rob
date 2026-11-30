using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionSearchSetSessionIdOptionsInternal : ISettable<SessionSearchSetSessionIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionId;

		public void Set(ref SessionSearchSetSessionIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
