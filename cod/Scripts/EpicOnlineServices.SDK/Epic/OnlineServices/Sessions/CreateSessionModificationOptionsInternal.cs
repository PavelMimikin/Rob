using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct CreateSessionModificationOptionsInternal : ISettable<CreateSessionModificationOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_BucketId;

		private uint m_MaxPlayers;

		private IntPtr m_LocalUserId;

		private int m_PresenceEnabled;

		private IntPtr m_SessionId;

		private int m_SanctionsEnabled;

		private IntPtr m_AllowedPlatformIds;

		private uint m_AllowedPlatformIdsCount;

		public void Set(ref CreateSessionModificationOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
