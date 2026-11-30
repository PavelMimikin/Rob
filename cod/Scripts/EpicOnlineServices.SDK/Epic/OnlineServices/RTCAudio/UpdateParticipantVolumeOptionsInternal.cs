using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct UpdateParticipantVolumeOptionsInternal : ISettable<UpdateParticipantVolumeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_ParticipantId;

		private float m_Volume;

		public void Set(ref UpdateParticipantVolumeOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
