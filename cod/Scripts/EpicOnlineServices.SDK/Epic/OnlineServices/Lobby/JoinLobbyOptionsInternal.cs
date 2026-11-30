using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct JoinLobbyOptionsInternal : ISettable<JoinLobbyOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyDetailsHandle;

		private IntPtr m_LocalUserId;

		private int m_PresenceEnabled;

		private IntPtr m_LocalRTCOptions;

		private int m_CrossplayOptOut;

		private LobbyRTCRoomJoinActionType m_RTCRoomJoinActionType;

		public void Set(ref JoinLobbyOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
