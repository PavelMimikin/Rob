using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct GetRTCRoomNameOptionsInternal : ISettable<GetRTCRoomNameOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LocalUserId;

		public void Set(ref GetRTCRoomNameOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
