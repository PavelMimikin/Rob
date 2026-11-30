using System;

namespace Epic.OnlineServices.RTC
{
	internal struct AddNotifyParticipantStatusChangedOptionsInternal : ISettable<AddNotifyParticipantStatusChangedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		public void Set(ref AddNotifyParticipantStatusChangedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
