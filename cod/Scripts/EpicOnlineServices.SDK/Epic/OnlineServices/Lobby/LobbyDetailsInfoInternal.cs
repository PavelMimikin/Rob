using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LobbyDetailsInfoInternal : IGettable<LobbyDetailsInfo>
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LobbyOwnerUserId;

		private LobbyPermissionLevel m_PermissionLevel;

		private uint m_AvailableSlots;

		private uint m_MaxMembers;

		private int m_AllowInvites;

		private IntPtr m_BucketId;

		private int m_AllowHostMigration;

		private int m_RTCRoomEnabled;

		private int m_AllowJoinById;

		private int m_RejoinAfterKickRequiresInvite;

		private int m_PresenceEnabled;

		private IntPtr m_AllowedPlatformIds;

		private uint m_AllowedPlatformIdsCount;

		public void Get(out LobbyDetailsInfo other)
		{
			other = default(LobbyDetailsInfo);
		}
	}
}
