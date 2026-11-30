using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct AddNotifyRTCRoomConnectionChangedOptionsInternal : ISettable<AddNotifyRTCRoomConnectionChangedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId_DEPRECATED;

		private IntPtr m_LocalUserId_DEPRECATED;

		public void Set(ref AddNotifyRTCRoomConnectionChangedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
