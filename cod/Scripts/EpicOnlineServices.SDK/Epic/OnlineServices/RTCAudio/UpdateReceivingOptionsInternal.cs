using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct UpdateReceivingOptionsInternal : ISettable<UpdateReceivingOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_ParticipantId;

		private int m_AudioEnabled;

		public void Set(ref UpdateReceivingOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
