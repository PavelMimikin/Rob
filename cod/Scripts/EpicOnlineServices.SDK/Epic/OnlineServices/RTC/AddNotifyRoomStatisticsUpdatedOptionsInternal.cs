using System;

namespace Epic.OnlineServices.RTC
{
	internal struct AddNotifyRoomStatisticsUpdatedOptionsInternal : ISettable<AddNotifyRoomStatisticsUpdatedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		public void Set(ref AddNotifyRoomStatisticsUpdatedOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
