using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct CreateLobbyOptionsInternal : ISettable<CreateLobbyOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_MaxLobbyMembers;

		private LobbyPermissionLevel m_PermissionLevel;

		private int m_PresenceEnabled;

		private int m_AllowInvites;

		private IntPtr m_BucketId;

		private int m_DisableHostMigration;

		private int m_EnableRTCRoom;

		private IntPtr m_LocalRTCOptions;

		private IntPtr m_LobbyId;

		private int m_EnableJoinById;

		private int m_RejoinAfterKickRequiresInvite;

		private IntPtr m_AllowedPlatformIds;

		private uint m_AllowedPlatformIdsCount;

		private int m_CrossplayOptOut;

		private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType;

		public void Set(ref CreateLobbyOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
