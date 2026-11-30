using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct LeaveRTCRoomOptionsInternal : ISettable<LeaveRTCRoomOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LocalUserId;

		public void Set(ref LeaveRTCRoomOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
