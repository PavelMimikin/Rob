using System;

namespace Epic.OnlineServices.CustomInvites
{
	internal struct RejectRequestToJoinOptionsInternal : ISettable<RejectRequestToJoinOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public void Set(ref RejectRequestToJoinOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
