using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct CopySessionHandleForPresenceOptionsInternal : ISettable<CopySessionHandleForPresenceOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref CopySessionHandleForPresenceOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
