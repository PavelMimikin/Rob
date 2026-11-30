using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct CopySessionHandleByInviteIdOptionsInternal : ISettable<CopySessionHandleByInviteIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_InviteId;

		public void Set(ref CopySessionHandleByInviteIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
