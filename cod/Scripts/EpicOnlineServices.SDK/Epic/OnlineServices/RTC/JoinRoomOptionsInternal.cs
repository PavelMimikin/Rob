using System;

namespace Epic.OnlineServices.RTC
{
	internal struct JoinRoomOptionsInternal : ISettable<JoinRoomOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_ClientBaseUrl;

		private IntPtr m_ParticipantToken;

		private IntPtr m_ParticipantId;

		private JoinRoomFlags m_Flags;

		private int m_ManualAudioInputEnabled;

		private int m_ManualAudioOutputEnabled;

		public void Set(ref JoinRoomOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
