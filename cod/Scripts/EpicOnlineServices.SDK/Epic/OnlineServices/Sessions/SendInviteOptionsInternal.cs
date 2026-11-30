using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SendInviteOptionsInternal : ISettable<SendInviteOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref SendInviteOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
