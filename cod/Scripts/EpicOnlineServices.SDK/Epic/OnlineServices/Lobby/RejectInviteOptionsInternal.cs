using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct RejectInviteOptionsInternal : ISettable<RejectInviteOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_InviteId;

		private IntPtr m_LocalUserId;

		public void Set(ref RejectInviteOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
