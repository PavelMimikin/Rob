using System;

namespace Epic.OnlineServices.RTC
{
	internal struct LeaveRoomOptionsInternal : ISettable<LeaveRoomOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		public void Set(ref LeaveRoomOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
