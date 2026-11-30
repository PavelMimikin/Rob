using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct RejectInviteOptionsInternal : ISettable<RejectInviteOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_InviteId;

		public void Set(ref RejectInviteOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
