using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct ActiveSessionInfoInternal : IGettable<ActiveSessionInfo>
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_LocalUserId;

		private OnlineSessionState m_State;

		private IntPtr m_SessionDetails;

		public void Get(out ActiveSessionInfo other)
		{
			other = default(ActiveSessionInfo);
		}
	}
}
