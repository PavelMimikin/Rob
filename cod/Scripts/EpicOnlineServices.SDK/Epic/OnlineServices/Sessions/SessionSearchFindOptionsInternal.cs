using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionSearchFindOptionsInternal : ISettable<SessionSearchFindOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref SessionSearchFindOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
