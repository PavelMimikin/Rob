using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct JoinLobbyByIdOptionsInternal : ISettable<JoinLobbyByIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LocalUserId;

		private int m_PresenceEnabled;

		private IntPtr m_LocalRTCOptions;

		private int m_CrossplayOptOut;

		private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType;

		public void Set(ref JoinLobbyByIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
