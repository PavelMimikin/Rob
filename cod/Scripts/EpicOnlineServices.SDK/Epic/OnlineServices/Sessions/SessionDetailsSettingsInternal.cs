using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionDetailsSettingsInternal : IGettable<SessionDetailsSettings>
	{
		private int m_ApiVersion;

		private IntPtr m_BucketId;

		private uint m_NumPublicConnections;

		private int m_AllowJoinInProgress;

		private OnlineSessionPermissionLevel m_PermissionLevel;

		private int m_InvitesAllowed;

		private int m_SanctionsEnabled;

		private IntPtr m_AllowedPlatformIds;

		private uint m_AllowedPlatformIdsCount;

		public void Get(out SessionDetailsSettings other)
		{
			other = default(SessionDetailsSettings);
		}
	}
}
