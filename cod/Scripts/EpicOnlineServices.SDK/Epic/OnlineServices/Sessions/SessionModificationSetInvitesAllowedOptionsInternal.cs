using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionModificationSetInvitesAllowedOptionsInternal : ISettable<SessionModificationSetInvitesAllowedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private int m_InvitesAllowed;

		public void Set(ref SessionModificationSetInvitesAllowedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
