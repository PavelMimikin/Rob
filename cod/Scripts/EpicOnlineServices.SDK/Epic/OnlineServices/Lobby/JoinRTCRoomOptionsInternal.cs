using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct JoinRTCRoomOptionsInternal : ISettable<JoinRTCRoomOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LocalUserId;

		private IntPtr m_LocalRTCOptions;

		public void Set(ref JoinRTCRoomOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
