using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct QueryInvitesOptionsInternal : ISettable<QueryInvitesOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		public void Set(ref QueryInvitesOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
