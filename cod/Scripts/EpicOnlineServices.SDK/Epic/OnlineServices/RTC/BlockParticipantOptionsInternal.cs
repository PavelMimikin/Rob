using System;

namespace Epic.OnlineServices.RTC
{
	internal struct BlockParticipantOptionsInternal : ISettable<BlockParticipantOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_ParticipantId;

		private int m_Blocked;

		public void Set(ref BlockParticipantOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
