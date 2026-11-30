using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AddNotifyParticipantUpdatedOptionsInternal : ISettable<AddNotifyParticipantUpdatedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		public void Set(ref AddNotifyParticipantUpdatedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
