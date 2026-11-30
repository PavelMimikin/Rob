using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct GetInviteCountOptionsInternal : ISettable<GetInviteCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref GetInviteCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
