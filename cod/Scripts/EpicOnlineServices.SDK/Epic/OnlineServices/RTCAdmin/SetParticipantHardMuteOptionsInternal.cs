using System;

namespace Epic.OnlineServices.RTCAdmin
{
	internal struct SetParticipantHardMuteOptionsInternal : ISettable<SetParticipantHardMuteOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_RoomName;

		private IntPtr m_TargetUserId;

		private int m_Mute;

		public void Set(ref SetParticipantHardMuteOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
