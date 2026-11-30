using System;

namespace Epic.OnlineServices.Friends
{
	internal struct RejectInviteOptionsInternal : ISettable<RejectInviteOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref RejectInviteOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
