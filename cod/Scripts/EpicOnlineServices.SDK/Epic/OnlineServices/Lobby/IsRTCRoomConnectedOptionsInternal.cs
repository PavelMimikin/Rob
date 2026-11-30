using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct IsRTCRoomConnectedOptionsInternal : ISettable<IsRTCRoomConnectedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		private IntPtr m_LocalUserId;

		public void Set(ref IsRTCRoomConnectedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
