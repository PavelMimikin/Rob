using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionDetailsInfoInternal : IGettable<SessionDetailsInfo>
	{
		private int m_ApiVersion;

		private IntPtr m_SessionId;

		private IntPtr m_HostAddress;

		private uint m_NumOpenPublicConnections;

		private IntPtr m_Settings;

		private IntPtr m_OwnerUserId;

		private IntPtr m_OwnerServerClientId;

		public void Get(out SessionDetailsInfo other)
		{
			other = default(SessionDetailsInfo);
		}
	}
}
